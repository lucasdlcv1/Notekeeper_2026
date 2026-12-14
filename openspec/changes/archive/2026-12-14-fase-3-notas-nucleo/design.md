# Design

## Context

Ver `proposal.md` — Why. As Fases 0, 1 e 2 estão concluídas: a solução tem quatro projetos, o schema `Notes`, `Categories` e `NoteCategories` já existe com índices, FKs e query filter de soft delete, e o fluxo de categorias está implementado ponta a ponta com o padrão serviço → repositório → `DbContext`.

A Fase 3 adiciona a camada de aplicação e persistência de notas. Não há controller de notas, views, seed nem migration nesta change. O domínio `Note` e o mapeamento EF Core já foram entregues na Fase 1; o trabalho é preencher `Application` e `Infrastructure`, seguindo o padrão já usado por `CategoryService` e `CategoryRepository`.

## Goals / Non-Goals

**Goals:**

- Entregar contratos e casos de uso de notas reutilizáveis pela Fase 4.
- Concentrar as regras de criação, edição, exclusão lógica, prioridade, auditoria e vínculos na Application.
- Implementar a consulta de notas com inclusão de categorias, filtro OU e ordenação estável.
- Reaproveitar o schema e o `ApplyAuditTimestamps` existentes, sem migration.
- Manter a direção das dependências: Web → Application/Infrastructure → Domain.

**Non-Goals:**

- Criar `NotesController`, view models ou views.
- Implementar o filtro visual, confirmação de exclusão ou mensagens na interface.
- Alterar o CRUD de categorias ou o comportamento observável da capability `categories`.
- Introduzir seed, testes automatizados, busca, paginação ou autenticação.
- Alterar o schema, os índices ou as FKs existentes.

## Decisions

### Application orquestra; repositórios apenas persistem

- `NoteService` normaliza a entrada, executa o validador, resolve categorias, aplica as regras e converte entidades em `NoteDto`.
- `INoteRepository` cuida apenas de consultas e gravação de `Note` via EF Core.
- `ICategoryRepository` continua responsável por categorias; recebe apenas `GetByIdsAsync` para a sincronização.
- **Alternativa descartada:** controller acessando `DbContext` ou entidades. Quebraria a separação adotada na Fase 2 e impediria a Fase 4 de reutilizar as regras.

### Contrato de notas

- `INoteRepository` expõe:
  - `GetAllAsync(IReadOnlyCollection<int>? categoriaIds, CancellationToken)`.
  - `GetByIdAsync(int id, CancellationToken)` com categorias incluídas.
  - `AddAsync`, `UpdateAsync` e `DeleteAsync` recebendo `Note`.
- `INoteService` expõe `GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync` e `DeleteAsync`.
- `NoteInput` contém `Titulo`, `Descricao`, `Prioridade` e `CategoriaIds`.
- `NoteDto` contém `Id`, `Titulo`, `Descricao`, `Prioridade`, `CriadoEm`, `AtualizadoEm` e a lista de `CategoryDto` vinculadas.
- **Alternativa descartada:** expor entidades de domínio para a Web. Acoplaria a UI ao modelo de persistência e repetiria a decisão já tomada para categorias.

### Consulta com filtro OU e ordenação estável

- `NoteRepository.GetAllAsync` parte de `Notes` com `AsNoTracking()` e `Include(note => note.Categorias)`.
- O query filter global `!IsDeleted` já limita a notas ativas; nenhuma condição adicional de exclusão é necessária.
- Quando `categoriaIds` tiver elementos, aplica `Where(note => note.Categorias.Any(categoria => categoriaIds.Contains(categoria.Id)))`. Sem elementos, não aplica predicado.
- A ordenação é `CriadoEm` decrescente e, como desempate determinístico, `Id` decrescente.
- **Alternativa descartada:** juntar `NoteCategories` manualmente. A navegação muitos-para-muitos já existe e o `Any/Contains` traduz para SQL de forma simples.

### Sincronização exata de categorias

- `NoteService` remove identificadores duplicados antes de consultar as categorias.
- `CategoryRepository.GetByIdsAsync` retorna categorias **rastreadas** pelo `DbContext`; não usa `AsNoTracking`, pois as entidades serão anexadas à coleção da nota.
- A validação compara a quantidade de categorias encontradas com a quantidade de identificadores distintos. Se faltar alguma, lança `AppValidationException` com chave vazia e mensagem “Uma ou mais categorias selecionadas não existem.”.
- Na criação, as categorias são atribuídas à coleção antes de `AddAsync`.
- Na edição, a nota é carregada com `Include(Categorias)`, a coleção é limpa e as categorias validadas são adicionadas. O EF Core grava as remoções e inclusões na tabela de vínculo.
- **Alternativa descartada:** usar `GetAllAsync` de categorias e filtrar em memória. Retornaria entidades `AsNoTracking`, com risco de rastreamento incorreto ao montar a navegação, além de carregar categorias desnecessárias.

### Soft delete de notas

- `NoteRepository.DeleteAsync` define `note.IsDeleted = true` e chama `SaveChangesAsync`.
- `ApplyAuditTimestamps` detecta a entidade modificada e renova `AtualizadoEm`, preservando `CriadoEm`.
- O query filter global esconde a nota de listagens, filtros e carregamentos de edição.
- **Alternativa descartada:** remover fisicamente a nota. Contrariaria a decisão de auditoria e o roadmap de lixeira/restauração.

### Normalização, prioridade e validação

- `NoteService` apara `Titulo` e `Descricao`; texto vazio após o `Trim` vira `null`.
- A prioridade padrão é `Media`, refletida no valor inicial de `NoteInput` e garantida pela regra do serviço.
- `NoteInputValidator` aplica:
  - título com no máximo 120 caracteres;
  - descrição com no máximo 4.000 caracteres;
  - prioridade pertencente ao enum `NotePriority`.
- Falhas do validador viram `AppValidationException`, agrupadas por propriedade.
- **Alternativa descartada:** validar apenas com DataAnnotations na Web. A regra precisa existir na Application para a Fase 4 e para qualquer outro consumidor.

### DTO preserva o título bruto

- `NoteDto.Titulo` mantém o valor gravado, inclusive `null` ou vazio.
- O fallback “(Sem título)” é responsabilidade da Web na Fase 4. Aplicá-lo no DTO contaminaria o formulário de edição com um título fictício.
- **Alternativa descartada:** preencher o fallback no serviço. Facilitaria a listagem, mas criaria um valor que não corresponde ao banco.

### Erros de categorias inexistentes

- A mensagem é adicionada ao `ModelState` com chave vazia, para aparecer no `asp-validation-summary="ModelOnly"` da Fase 4.
- A validação ocorre antes de qualquer gravação, garantindo que não haja persistência parcial.
- **Alternativa descartada:** retornar um resultado tipado até o controller. O projeto já padronizou `AppValidationException` e o padrão será reutilizado.

### Auditoria e datas

- Nenhuma alteração em `NoteKeeperDbContext`; `ApplyAuditTimestamps` já define as duas datas na inclusão e renova apenas `AtualizadoEm` na modificação.
- As datas permanecem em UTC no armazenamento e no DTO; a conversão para hora local continua na Web.
- **Alternativa descartada:** preencher datas no `NoteService`. Centralizar no `DbContext` mantém consistência com categorias.

### Registro na DI

- `AddApplication` registra `INoteService`, `NoteService`, `IValidator<NoteInput>` e `NoteInputValidator`.
- `AddInfrastructure` registra `INoteRepository` e `NoteRepository`.
- **Alternativa descartada:** registrar manualmente no `Program.cs`. A composição por extensão já é o padrão da solução.

### Sem migration

- O schema da Fase 1 já contém `Notes`, `NoteCategories`, `IX_Notes_IsDeleted_CriadoEm`, `IX_NoteCategories_CategoryId`, FKs em cascata e query filters.
- A Fase 3 é somente código; não há nova coluna, tabela ou índice.
- **Alternativa descartada:** criar migration vazia para registrar a fase. Não agrega valor e polui o histórico.

## Risks / Trade-offs

- **Categoria removida entre a validação e o `SaveChanges`** → a FK pode falhar com `DbUpdateException`. O cenário é improvável no uso local e de usuário único; fica registrado para o ciclo pós-MVP, sem tratamento específico nesta fase.
- **Sem testes automatizados** → regressões em filtro, vínculos e soft delete dependem do checklist manual da Fase 4. O TDD já registra a dívida e prevê xUnit no próximo ciclo.
- **Entidades rastreadas em `GetByIdAsync`** → leituras e edições compartilham o `DbContext` scoped. É o comportamento esperado para edição; consultas somente leitura usam `GetAllAsync` com `AsNoTracking`.
- **Filtro com muitos identificadores** → o `IN` gerado pode crescer, mas o volume esperado é de dezenas a poucas centenas de notas e categorias; não há paginação nesta entrega.
- **Fallback de título fora do DTO** → a listagem da Fase 4 precisa aplicar “(Sem título)” explicitamente. A decisão evita corromper a edição e será coberta pelos testes manuais.
- **Sem paginação ou busca** → a lista pode degradar com volume alto, risco já aceito no MVP.

## Migration Plan

Não há migration nem alteração de banco. A entrega é compilada e revisada; a validação funcional ocorre na Fase 4, quando a interface de notas existir. O rollback consiste em reverter o commit da Fase 3; como não há alteração de schema nem seed, nenhum dado precisa ser desfeito.

## Open Questions

Nenhuma. As decisões pendentes para a Fase 4 são de interface e não alteram os contratos definidos aqui.
