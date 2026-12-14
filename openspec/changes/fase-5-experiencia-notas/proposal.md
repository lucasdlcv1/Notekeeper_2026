# Proposal

## Why

A Fase 5 ainda não foi entregue: o NoteKeeper não possui seed idempotente, não aplica migrations na inicialização de Development e a experiência de uso ainda não foi polida. Além disso, o produto precisa abrir diretamente nas notas, apresentá-las como post-its com descrição visível, permitir checklists opcionais com percentual de conclusão e adaptar a interface ao tema claro ou escuro do sistema.

## What Changes

- Alterar a rota padrão e a navegação para abrir o NoteKeeper diretamente na seção de notas.
- Transformar a listagem de notas em post-its responsivos, exibindo descrição, prioridade, categorias, data e ações com ícones.
- Compactar o filtro de categorias, incluir busca por título e manter categorias selecionadas fixas e destacadas no início.
- Adicionar checklist opcional por nota, com itens de até 200 caracteres, limite de 50 itens e percentual calculado pelos checks.
- Permitir marcar e desmarcar itens diretamente no post-it, preservando o filtro atual.
- Adicionar editor de checklist no formulário de nota, com ativação opcional, inclusão, remoção e edição de itens.
- Implementar tema claro/escuro automático conforme `prefers-color-scheme`, com alternância manual em três estados (`Sistema`, `Claro`, `Escuro`) e persistência no navegador.
- Implementar seed idempotente com categorias e notas simples de exemplo, restrito a Development e sem checklists.
- Aplicar migrations e seed na inicialização em Development.
- Atualizar PRD, TDD, README e as specs OpenSpec.
- Manter a entrega server-rendered, sem API pública, SPA, projeto separado de frontend ou testes automatizados nesta fase.

## Capabilities

### New Capabilities

- `theme`: comportamento de aparência da interface, incluindo tema automático pelo sistema, alternância manual, persistência da escolha e legibilidade nos dois temas.
- `seed`: dados de exemplo e inicialização do banco em Development, incluindo seed idempotente e aplicação de migrations no startup.

### Modified Capabilities

- `notes`: a página de notas passa a usar post-its com descrição e ações com ícones; o filtro de categorias fica compacto, com busca e categorias selecionadas fixas e destacadas; o formulário e a listagem ganham checklist opcional com percentual; a seção de notas passa a ser a abertura padrão; as operações de toggle de checklist entram na proteção antifalsificação.

## Impact

- **Domain:** nova entidade `NoteChecklistItem` e coleção `Checklist` em `Note`.
- **Application:** novos DTO/input de checklist, validação de itens, sincronização na edição, cálculo do percentual e operação de toggle.
- **Infrastructure:** configuração de `NoteChecklistItems`, inclusão no `NoteKeeperDbContext`, ajustes no repositório de notas, migration `AddNoteChecklistItems` e componentes de seed/inicialização.
- **Web:** alteração de rota padrão, `NotesController`, view models, views de notas, layout, CSS de post-its, JavaScript do editor de checklist e controle de tema.
- **Banco:** nova tabela `NoteChecklistItems` com FK em cascata e índice por nota/ordem; nenhuma alteração nas colunas existentes de `Notes`.
- **Rotas:** `/` passa a renderizar a listagem de notas; nova ação POST para toggle de item de checklist.
- **Dependências:** nenhuma nova; permanecem .NET 10, ASP.NET Core MVC, EF Core 10 e Bootstrap 5.3.3.
- **Fora de escopo:** arrastar/reordenar post-its, reordenar itens de checklist, rich text, anexos, busca textual de notas, paginação, autenticação, API/SPA e testes automatizados.
