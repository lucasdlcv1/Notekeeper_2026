# Proposal

## Why

A Fase 3 entregou os contratos e a persistência de notas, mas o NoteKeeper ainda não expõe o CRUD de notas na interface: não é possível criar, listar, editar, excluir nem filtrar notas pela aplicação. Sem essa camada, o MVP não atende à jornada principal do PRD nem aos itens de notas do checklist manual do TDD.

## What Changes

- Criar `NotesController` com listagem, criação, edição e exclusão de notas.
- Criar view models dedicados para lista, formulário, filtro e confirmação de exclusão.
- Criar views Razor de listagem, criação, edição e exclusão, com partial compartilhado de formulário.
- Adicionar formulário com título, descrição, prioridade (`Baixa`, `Média`, `Alta`) e seleção múltipla de categorias.
- Implementar filtro por categorias com semântica **OU** por meio de formulário GET com checkboxes e comando para limpar a seleção.
- Exibir prioridade, categorias, data de criação em hora local e o fallback "(Sem título)" na listagem.
- Apresentar estados vazios distintos: sem notas, sem resultados para o filtro e sem categorias cadastradas.
- Adicionar confirmação de exclusão e mensagens de sucesso/erro em PT-BR.
- Incluir o link "Notas" na navegação principal para tornar as telas alcançáveis.
- Não alterar `Application`, `Infrastructure`, schema, migrations, seed ou DI.
- Não entregar testes automatizados nesta change; a validação é manual pelo checklist do TDD.

## Capabilities

### New Capabilities

<!-- Nenhuma. A capability notes já existe em openspec/specs/notes/spec.md desde o arquivamento da Fase 3. -->

### Modified Capabilities

- `notes`: adicionar os requisitos de interface para listagem, formulário de criação/edição, filtro OU, confirmação de exclusão, feedback, navegação e proteção das operações de escrita.

## Impact

- **Web:** novos `NotesController`, view models em `Models/Notes`, views em `Views/Notes`, extensões de exibição de prioridade/título e atualização de `_ViewImports` e `_Layout`.
- **Rotas:** `/Notes` (Index com filtro), `/Notes/Create`, `/Notes/Edit/{id}` e `/Notes/Delete/{id}`, todas server-rendered.
- **Application/Infrastructure:** nenhuma alteração; a interface consome `INoteService` e `ICategoryService` já entregues.
- **Banco:** nenhuma migration ou alteração de schema; reaproveita `Notes`, `NoteCategories`, índices e query filter de soft delete.
- **Dependências:** nenhuma nova; ASP.NET Core MVC, EF Core 10 e FluentValidation 12.
- **Fora de escopo:** seed, aplicação automática de migrations, polimento geral de layout, busca, paginação, API, SPA e testes automatizados (Fases 5 e 7).
