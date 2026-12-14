# Proposal

## Why

A Fase 2 do NoteKeeper (categorias ponta a ponta) entrou em código antes de o OpenSpec ser configurado no repositório, de modo que o comportamento já entregue não possui especificação normativa rastreável. Registrar essa fase agora consolida o CRUD de categorias como baseline verificável, alinha o código ao PRD/TDD e permite que as fases seguintes (notas e filtro) dependam de requisitos explícitos em vez de conhecimento implícito.

Este é um change **retrospectivo**: o código existe e não será alterado nesta fase de planejamento. Os artefatos descrevem o comportamento implementado e servem de base para arquivamento e para as próximas fases.

## What Changes

- Documentar a capacidade de gerenciamento de categorias: listar, criar, renomear e excluir.
- Formalizar as regras de título obrigatório, aparado, com até 60 caracteres e único sem diferenciar maiúsculas de minúsculas.
- Formalizar o tratamento de duplicidade em duas camadas (validação na Application + índice único no banco) com mensagem amigável no formulário.
- Formalizar a exclusão de categoria: confirmação na interface, remoção apenas dos vínculos com notas e preservação das notas.
- Registrar a auditoria de criação/atualização em UTC com exibição em hora local.
- Registrar a navegação e os estados de interface (lista, estado vazio, formulários, confirmação de exclusão) em PT-BR e responsivos.
- Nenhuma alteração funcional ou de código nesta change; as tarefas refletem o que já foi implementado e validado.

## Capabilities

### New Capabilities

- `categories`: gerenciamento do ciclo de vida de categorias (listagem, criação, renomeação e exclusão), incluindo regras de título único, validação amigável, auditoria e preservação das notas ao excluir.

### Modified Capabilities

<!-- Nenhuma capacidade existente; o projeto ainda não possui specs em openspec/specs. -->

## Impact

- **Código existente (sem alterações nesta change):** `Category`, `CategoryConfiguration`, `NoteKeeperDbContext` (timestamps), `ICategoryRepository`/`CategoryRepository`, `CategoryService`, `CategoryInputValidator`, `CategoriesController`, view models e views de `Categories`.
- **Banco:** tabela `Categories`, índice único `IX_Categories_Titulo`, FK `NoteCategories.CategoryId` com `ON DELETE CASCADE`.
- **Interface:** rotas `/Categories` (Index, Create, Edit, Delete) e navegação principal.
- **Dependências:** EF Core 10, FluentValidation 12 e ASP.NET Core MVC no .NET 10; nenhuma dependência nova.
- **Fora de escopo:** criação/edição de notas, filtro por categoria, seed e busca/paginação (fases posteriores).
