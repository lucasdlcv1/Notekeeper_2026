# Design

## Context

Ver `proposal.md` — Why. A Fase 3 entregou `INoteService`, `NoteService`, `NoteDto`, `NoteInput`, `INoteRepository`, `NoteRepository`, validação e filtro OU na Application/Infrastructure. A Fase 4 é exclusivamente Web: expor esses contratos na interface MVC, seguindo o padrão já usado por `CategoriesController`, seus view models e suas views.

O projeto é ASP.NET Core MVC com Razor Views, Bootstrap 5 e validação server-side via FluentValidation na Application. `AppValidationException` já é traduzida para `ModelState` por `AddToModelState`, e as datas UTC já são convertidas para hora local por `ToLocalTimeFromUtc`. A capability `notes` foi consolidada em `openspec/specs/notes/spec.md` antes desta change.

## Goals / Non-Goals

**Goals:**

- Expor o CRUD de notas e o filtro por categorias em páginas server-rendered.
- Manter o controller fino, trabalhando com DTOs e view models, sem acessar `DbContext`.
- Oferecer formulário com prioridade e seleção múltipla de categorias, com validação amigável.
- Garantir listagem responsiva, estados vazios claros e confirmação de exclusão.
- Reutilizar os padrões de view model, feedback e antifalsificação da Fase 2.

**Non-Goals:**

- Alterar `Application`, `Infrastructure`, schema, migrations, DI ou seed.
- Criar API, endpoints JSON, SPA ou projeto de frontend separado.
- Implementar busca, paginação, ordenação configurável ou autenticação.
- Refazer o layout geral ou a navegação completa; o polimento fica na Fase 5.
- Introduzir testes automatizados; a validação é o checklist manual do TDD.

## Decisions

### Controller orquestra serviços; view models isolam a UI

- `NotesController` depende de `INoteService` e `ICategoryService` e nunca acessa `DbContext` nem entidades de domínio.
- A Web mapeia `NoteDto`/`CategoryDto` para view models dedicados, como na Fase 2.
- **Alternativa descartada:** usar `NoteDto` diretamente nas views. Acoplaria a UI ao contrato da Application e misturaria dados de saída com validação de entrada.

### Filtro por checkboxes e envio GET, sem JavaScript

- A página de notas contém um formulário `GET` com checkboxes `name="categoriaIds"` e um botão "Filtrar".
- O controller recebe `int[]? categoriaIds`, remove duplicatas e chama `INoteService.GetAllAsync`.
- A seleção fica na URL (`/Notes?categoriaIds=1&categoriaIds=2`) e é refletida nos checkboxes ao recarregar.
- O comando "Limpar filtro" é um link para `/Notes`, sem query string.
- **Alternativa descartada:** auto-submit ao marcar/desmarcar. Seria mais fluido, mas exigiria JavaScript e cuidado extra com acessibilidade. **Alternativa descartada:** links por categoria; simplificaria a página, mas tornaria a combinação OU menos explícita.

### Redirecionar para a lista sem filtro após criar, editar ou excluir

- As operações bem-sucedidas usam `TempData["SuccessMessage"]` e redirecionam para `Index` sem parâmetros.
- **Alternativa descartada:** preservar o filtro via `returnUrl`. Melhoraria a continuidade, mas exigiria propagar o estado por formulários, redirects e casos de erro; o MVP prioriza simplicidade.

### Listagem em cards responsivos

- Cada nota é exibida em um card com título (ou fallback), badge de prioridade, badges de categorias, data de criação local e ações Editar/Excluir.
- Badges e ações usam utilitários Bootstrap (`d-flex`, `flex-wrap`, `gap-*`) para quebrar linha em telas pequenas.
- **Alternativa descartada:** tabela responsiva como a de categorias. É mais densa, porém menos legível e mais apertada em janelas pequenas.

### Link "Notas" já na Fase 4

- `_Layout.cshtml` recebe o link "Notas" para tornar as telas alcançáveis.
- O restante do polimento de navegação, layout e estados fica na Fase 5.
- **Alternativa descartada:** deixar o acesso apenas por URL até a Fase 5. A interface entregue ficaria inacessível pela navegação principal.

### View models dedicados

- `NotesIndexViewModel` agrega notas, categorias disponíveis, categorias selecionadas e flags de estado (`TemFiltro`, `TemCategorias`).
- `NoteFormViewModel` contém `Id?`, `Titulo?`, `Descricao?`, `Prioridade` (padrão `Media`), `CategoriaIds` e `CategoriasDisponiveis`.
- `NoteListItemViewModel` contém os dados de exibição da nota e suas categorias.
- `NoteDeleteViewModel` contém identificação e título da nota.
- `CategoryOptionViewModel` evita expor `CategoryDto` nas views.
- **Alternativa descartada:** um único view model para todas as telas. Misturaria responsabilidades e dificultaria a validação do formulário.

### Fallback de título e exibição de prioridade na Web

- O título bruto permanece no `NoteDto`; a Web aplica "(Sem título)" somente na exibição.
- Um helper centraliza o fallback para lista e confirmação de exclusão.
- Outro helper traduz `NotePriority` para "Baixa", "Média" e "Alta" e para a classe de badge correspondente.
- **Alternativa descartada:** preencher o fallback no DTO. Criaria um título fictício que contaminaria o formulário de edição, contrariando a decisão da Fase 3.

### Validação em duas camadas

- O formulário usa DataAnnotations para limites de 120/4.000 caracteres e validação da prioridade, melhorando a experiência no cliente.
- A regra canônica permanece no `NoteInputValidator` da Application; falhas retornam como `AppValidationException` e são adicionadas ao `ModelState`.
- Após erro de validação, o controller recarrega as categorias disponíveis antes de devolver a view, preservando os checkboxes.
- **Alternativa descartada:** validar apenas na Web. Outros consumidores da Application ficariam sem a regra, e a Fase 3 já centralizou a validação.

### Carregamento sequencial de notas e categorias

- `Index` carrega categorias e notas em sequência, pois ambas as consultas usam o mesmo `DbContext` scoped.
- **Alternativa descartada:** `Task.WhenAll`. Duas operações concorrentes no mesmo `DbContext` não são suportadas e podem falhar em tempo de execução.

### Confirmação de exclusão com POST antifalsificado

- A exclusão segue o padrão de categorias: `GET` exibe a confirmação; `POST` executa a exclusão lógica.
- Todas as operações de escrita usam `[ValidateAntiForgeryToken]`.
- Nota inexistente ou já excluída responde com `NotFound()`, graças ao query filter global de soft delete.
- **Alternativa descartada:** excluir diretamente na listagem. Contraria o requisito de confirmação explícita.

### Estados vazios distintos

- Sem notas e sem filtro: mensagem de lista vazia com comando para criar a primeira nota.
- Com filtro e sem resultados: mensagem específica do filtro com comando para limpar a seleção.
- Sem categorias cadastradas: aviso com link para criar categorias, sem impedir a listagem.
- **Alternativa descartada:** uma única mensagem genérica. Não ajudaria o usuário a entender se faltam notas ou se o filtro está restringindo demais.

## Risks / Trade-offs

- **Filtro perdido após criar/editar/excluir** → comportamento aceito: o redirect vai para a lista completa e o usuário reaplica o filtro. Um `returnUrl` pode ser adicionado em ciclo futuro.
- **Sem paginação nem busca** → a lista pode degradar com volume alto; risco já aceito no MVP e registrado no TDD.
- **Validação duplicada (Web + Application)** → as DataAnnotations melhoram a experiência, mas podem divergir das regras canônicas. Divergências devem ser corrigidas primeiro na Application.
- **Sem testes automatizados** → regressões dependem do checklist manual do TDD; xUnit está no roadmap pós-MVP.
- **Model binding de prioridade e checkboxes** → valores adulterados ou vazios precisam cair em `ModelState` inválido ou na validação da Application, sem gravar dados parciais.
- **Categorias recarregadas após erro** → esquecer esse passo faria os checkboxes desaparecerem; o design exige recarregar em todo retorno de formulário inválido.
- **Cards mais altos que linhas de tabela** → a lista fica mais longa, mas ganha legibilidade e responsividade; aceito para o volume esperado.

## Migration Plan

Não há migration nem alteração de banco. A entrega é apenas de código e documentação na Web. O rollback consiste em reverter o commit da Fase 4: as rotas de notas deixam de existir, sem impacto em dados. Após a implementação, atualizar o TDD e o README e arquivar a change para consolidar os requisitos de interface em `openspec/specs/notes/spec.md`.

## Open Questions

Nenhuma. As decisões de interface foram confirmadas antes da implementação: filtro por checkboxes com envio GET, redirect para a lista sem filtro, cards responsivos e link "Notas" na navegação já na Fase 4.
