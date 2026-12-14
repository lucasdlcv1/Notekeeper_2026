# Proposal

## Why

A Fase 2 entregou categorias ponta a ponta, mas o NoteKeeper ainda não possui o núcleo de notas: não há casos de uso, validação, persistência, relacionamento com categorias nem filtro. Sem essa camada, a Fase 4 (interface de notas) não tem contratos estáveis para consumir e o MVP não avança.

## What Changes

- Introduzir os contratos de aplicação de notas: `INoteRepository`, `NoteInput`, `NoteDto` e `INoteService`.
- Implementar `NoteService` com criação, consulta, listagem, edição e exclusão lógica.
- Implementar `NoteInputValidator` com os limites de título e descrição e a validação de prioridade.
- Implementar `NoteRepository` com inclusão de categorias, filtro por categorias com semântica **OU**, ordenação por criação decrescente e soft delete.
- Sincronizar o conjunto exato de categorias na criação/edição e rejeitar categorias inexistentes com mensagem amigável.
- Estender `ICategoryRepository` com a leitura de categorias por identificadores para apoiar a sincronização.
- Registrar `INoteService`, `IValidator<NoteInput>` e `INoteRepository` na injeção de dependência.
- Não alterar o schema: `Notes`, `NoteCategories`, índices e query filter já existem desde a Fase 1.
- Não entregar controller, views, filtro visual, seed ou testes automatizados nesta change.

## Capabilities

### New Capabilities

- `notes`: ciclo de vida das notas (criar, consultar, listar, editar e excluir logicamente), prioridade, relacionamento muitos-para-muitos com categorias, filtro **OU** e auditoria de datas.

### Modified Capabilities

<!-- Nenhuma. A leitura de categorias por identificadores é um ajuste interno, sem mudança de comportamento observável da capability `categories`. -->

## Impact

- **Application:** novos `INoteRepository`, `NoteInput`, `NoteDto`, `INoteService`, `NoteService` e `NoteInputValidator`; extensão de `ICategoryRepository`.
- **Infrastructure:** novo `NoteRepository`; extensão de `CategoryRepository`; registro na DI.
- **Banco:** nenhuma migration ou alteração de schema; reaproveita `Notes`, `NoteCategories`, `IX_Notes_IsDeleted_CriadoEm`, `IX_NoteCategories_CategoryId` e o filtro global de soft delete.
- **Interface:** nenhuma alteração nesta fase; `NotesController` e views pertencem à Fase 4.
- **Dependências:** nenhuma nova; continua EF Core 10 e FluentValidation 12.
- **Fora de escopo:** interface de notas, filtro visual, seed, testes automatizados, busca, paginação e autenticação.
