# Design

## Context

Ver `proposal.md` — Why. Este é um change retrospectivo: a Fase 2 já está implementada e o `dotnet build NoteKeeper.slnx` passa sem erros ou avisos. O projeto usa Clean Architecture (Domain → Application → Infrastructure → Web), .NET 10 com ASP.NET Core MVC, EF Core 10 sobre SQL Server 2022 e FluentValidation 12. O OpenSpec acabou de ser configurado e ainda não possui specs principais.

A Fase 1 já entregou `Category`, `Note`, `NotePriority`, o `NoteKeeperDbContext`, o mapeamento N:N via `NoteCategories` e a migration `InitialCreate`, incluindo o índice único `IX_Categories_Titulo` e a collation `SQL_Latin1_General_CP1_CI_AS`.

## Goals / Non-Goals

**Goals:**

- Documentar a fatia vertical de categorias exatamente como ela está distribuída entre as camadas.
- Registrar as decisões que explicam o comportamento observável: unicidade em duas camadas, exclusão com cascata apenas nos vínculos, auditoria em UTC e tradução de erros para o formulário.
- Servir de referência para a Fase 3 (notas), que reutiliza `ICategoryRepository`, o padrão de serviço/validador e a tabela de vínculo.

**Non-Goals:**

- Alterar código, schema ou comportamento nesta change.
- Definir o CRUD de notas, o filtro OU ou o seed (Fases 3 a 5).
- Introduzir testes automatizados, autenticação, busca ou paginação.
- Alterar a arquitetura ou as versões de pacotes consolidadas no TDD.

## Decisions

### Clean Architecture com fatia vertical por caso de uso

- `Category` fica em `Domain` sem dependências de EF Core ou validação.
- `Application` expõe `ICategoryRepository`, `CategoryInput`, `CategoryDto`, `ICategoryService`, `CategoryService` e `CategoryInputValidator`.
- `Infrastructure` implementa o repositório com `NoteKeeperDbContext`.
- `Web` traduz DTOs em view models e falhas em `ModelState`.
- **Alternativa descartada:** controller acessando `DbContext` diretamente. Reduziria arquivos, mas quebraria a direção das dependências e impediria reutilizar as regras na Fase 3.

### Unicidade verificada na Application e garantida no banco

- `CategoryService` apara o título, executa o validador, consulta `TituloExistsAsync` ignorando a própria categoria na edição e lança `AppValidationException` com mensagem amigável.
- `CategoryRepository` captura `SqlException` 2601/2627 e converte em `DuplicateCategoryTitleException`, que o serviço transforma no mesmo erro amigável. Isso cobre a corrida entre duas gravações concorrentes.
- O índice único `IX_Categories_Titulo` é a garantia final; a collation CI fixada na coluna evita depender da configuração do servidor.
- **Alternativa descartada:** confiar apenas na checagem prévia. Duas requisições simultâneas poderiam passar pela checagem e falhar de forma não tratada no banco.

### Exclusão remove vínculos, nunca notas

- `DeleteAsync` carrega a categoria e chama `Remove`; o `SaveChanges` apaga a categoria.
- As FKs de `NoteCategories` usam `ON DELETE CASCADE`, então os vínculos são removidos pelo banco na mesma operação.
- `Notes` não participa da cascata; a exclusão de nota é lógica (`IsDeleted`). Assim, excluir uma categoria não altera nem remove notas, inclusive as soft-deleted.
- **Alternativa descartada:** remover vínculos manualmente na Application. Duplicaria a regra e deixaria brecha para inconsistência fora desse fluxo.

### Erros de validação como exceção de aplicação

- `AppValidationException` carrega um dicionário `propriedade → mensagens`.
- A Web usa `AddToModelState` e devolve a view com os valores digitados; `asp-validation-summary="ModelOnly"` cobre erros sem campo específico.
- **Alternativa descartada:** retornar `Result`/`ValidationResult` até o controller. Funcionaria, mas o projeto já adotou exceção dedicada e o padrão será reutilizado em notas.

### Auditoria no `DbContext`

- `NoteKeeperDbContext.ApplyAuditTimestamps` define `CriadoEm` e `AtualizadoEm` em UTC ao inserir e renova apenas `AtualizadoEm` ao modificar, marcando `CriadoEm` como não modificado.
- A exibição converte para hora local com `ToLocalTimeFromUtc` e formata `dd/MM/yyyy HH:mm`.
- **Alternativa descartada:** preencher datas no serviço. Centralizar no `DbContext` evita esquecimento em novos casos de uso e mantém consistência com notas.

### Interface MVC com view models dedicados

- `CategoriesController` expõe `Index`, `Create` (GET/POST), `Edit` (GET/POST) e `Delete` (GET/POST), todos os POST com `[ValidateAntiForgeryToken]`.
- View models: `CategoryListItemViewModel`, `CategoryFormViewModel` (com DataAnnotations para validação client-side) e `CategoryDeleteViewModel`.
- `_Form.cshtml` é compartilhado por criação e edição; a confirmação de exclusão avisa que as notas permanecem sem a categoria.
- **Alternativa descartada:** usar `CategoryDto` diretamente nas views. Acoplaria a UI ao contrato da Application e misturaria validação de entrada com dados de saída.

### Ordenação e mensagens

- A listagem ordena por `Titulo` no repositório; a Application não reordena.
- Sucesso usa `TempData["SuccessMessage"]` renderizado por `_Alerts`; o estado vazio oferece o comando de criação.
- **Alternativa descartada:** ordenar por `CriadoEm`. O TDD não fixa ordem para categorias, e a ordem alfabética facilita localizar uma categoria no filtro futuro.

## Risks / Trade-offs

- **Colisão de unicidade depende da collation** → a coluna fixa `SQL_Latin1_General_CP1_CI_AS` e o índice único complementa a validação da Application.
- **Validação duplicada (Web + Application)** → as DataAnnotations melhoram a experiência no cliente; a regra canônica permanece na Application. Divergências futuras devem ser corrigidas na Application primeiro.
- **Cascata apaga vínculos sem confirmação adicional** → a tela de exclusão explica explicitamente que as notas continuam existindo; a operação é transacional.
- **Sem testes automatizados** → a regressão é detectada apenas pelo checklist manual do TDD; testes xUnit estão no roadmap pós-MVP.
- **Datas sem `DateTimeKind` no retorno do SQL Server** → `ToLocalTimeFromUtc` trata valores `Unspecified` como UTC antes de converter, evitando deslocamento duplo.
- **Exclusão concorrente** → se a categoria desaparecer entre a leitura e o `SaveChanges`, o EF pode lançar `DbUpdateConcurrencyException` não tratada. O risco é baixo no cenário de usuário único local e fica registrado para o ciclo pós-MVP.

## Migration Plan

Não há migration nem deploy nesta change: o schema e o código já estão aplicados pela Fase 1/2. O rollback é o próprio histórico Git (`c4dd8aa`). A única ação operacional é arquivar a change após o aceite, criando a spec principal em `openspec/specs/categories/spec.md`.
