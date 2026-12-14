# Design

## Context

Ver `proposal.md` — Why. As Fases 0–4 entregaram domínio, persistência, CRUD de categorias e a interface de notas com filtro OU. O projeto é ASP.NET Core MVC com Razor Views, Bootstrap 5.3.3, EF Core 10 e FluentValidation 12; a listagem atual usa cards sem descrição nem checklist, a rota raiz aponta para `Home`, não há seed nem migrations automáticas em Development, e o layout usa algumas cores fixas de tema claro.

A capability `notes` já cobre CRUD, filtro, formulário, confirmação de exclusão, feedback, navegação e proteção antifalsificação. Esta change acrescenta comportamento de interface, checklist e tema, além da inicialização de dados de exemplo.

## Goals / Non-Goals

**Goals:**

- Modelar o checklist como parte do agregado de nota, com ordem e estado de conclusão.
- Manter o checklist opcional e ativável pelo usuário, sem obrigar notas simples a ter itens.
- Exibir post-its com descrição, prioridade, categorias, data, progresso do checklist e ações com ícones.
- Permitir toggle no post-it e edição no formulário, com percentual calculado no servidor.
- Oferecer filtro de categorias compacto, com busca por título e categorias selecionadas fixas e destacadas.
- Seguir o tema do sistema por padrão e permitir alternância manual persistente.
- Entregar seed idempotente e inicialização de banco em Development.
- Manter controller fino, sem acesso a `DbContext` ou entidades de domínio na Web.

**Non-Goals:**

- Reordenar itens de checklist ou post-its por arrastar e soltar.
- Rich text, anexos, busca textual de notas, paginação ou ordenação configurável.
- Preferência de tema armazenada no servidor ou por usuário.
- API pública, SPA, projeto separado de frontend ou testes automatizados nesta fase.
- Checklist nos dados de exemplo do seed.

## Decisions

### Checklist como entidade filha

- Criar `NoteChecklistItem` no domínio, com `Id`, `NoteId`, `Texto`, `Concluido` e `Ordem`.
- `Note` recebe a coleção `Checklist`; a configuração EF cria `NoteChecklistItems` com FK em cascata e índice `(NoteId, Ordem)`.
- **Alternativa descartada:** armazenar o checklist como JSON em `Notes`. Seria uma migration menor, mas enfraqueceria a integridade referencial, a validação por item e a consulta ordenada.

### Checklist opcional sem flag persistida

- A existência de itens define se a nota tem checklist. Não há coluna `TemChecklist`.
- No formulário, `UsarChecklist` é um controle apenas de UI. Desativar e salvar envia um checklist vazio ao serviço, que remove os itens.
- O formulário exibe um aviso de que os itens serão removidos ao desativar.
- **Alternativa descartada:** coluna booleana para “checklist ativo”. Permitiria checklist vazio, mas o percentual ficaria indefinido e o estado adicional não teria uso no MVP.

### Sincronização por identificador

- O formulário envia `Id`, `Texto` e `Concluido` de cada item.
- O serviço atualiza itens existentes, cria itens com `Id = 0` e remove os que não vieram no formulário.
- A ordem é atribuída pela posição no formulário.
- Preservar IDs evita que um toggle feito no post-it falhe após uma edição em outra aba.
- **Alternativa descartada:** apagar e recriar todos os itens em toda edição. Seria mais simples, mas invalidaria IDs e poderia causar `404` em toggles concorrentes.

### Percentual no servidor

- `Percentual = TotalItens == 0 ? 0 : Round(100 × Concluidos / Total)`.
- O percentual é calculado no mapeamento para o view model e renderizado na página.
- Sem itens, a listagem não exibe percentual nem barra de progresso.
- **Alternativa descartada:** calcular apenas no JavaScript. A fonte da verdade ficaria no cliente e poderia divergir do banco.

### Toggle no post-it via POST

- Cada item é um formulário POST com `noteId`, `itemId`, `concluido` e os `categoriaIds` do filtro atual.
- A ação `ToggleChecklistItem` valida o token antifalsificação, atualiza o item, renova `AtualizadoEm` e redireciona para a listagem com o filtro preservado.
- Nota inexistente ou excluída responde `404`.
- **Alternativa descartada:** endpoint JSON consumido por JavaScript. Contraria a decisão de aplicação server-rendered sem API pública.

### Post-it com cores por prioridade

- A grade Bootstrap existente é mantida; cada card recebe a classe `.postit` e uma variante por prioridade.
- Baixa usa verde-menta, Média usa amarelo e Alta usa coral, com fita adesiva, sombra e cantos retos.
- A descrição é renderizada com quebras de linha preservadas e sem truncamento.
- **Alternativa descartada:** todos os post-its amarelos. A cor por prioridade reforça a informação já existente no badge e ajuda a leitura rápida.

### Tema automático com alternância manual

- O `<html>` recebe `data-bs-theme` definido por um script no `<head>`, antes do CSS, para evitar flash.
- A preferência é `Sistema` por padrão; o botão da navbar alterna `Sistema → Claro → Escuro`.
- A escolha manual é persistida em `localStorage`; no modo `Sistema`, mudanças em `prefers-color-scheme` são aplicadas em tempo real.
- CSS customizado usa variáveis com variantes clara e escura; classes fixas como `bg-white`, `text-dark` e `navbar-light` são removidas.
- **Alternativa descartada:** apenas `@media (prefers-color-scheme)` sem controle. Não atenderia ao botão manual escolhido.
- **Alternativa descartada:** preferência em cookie ou banco. O produto é de usuário único e sem login; `localStorage` é suficiente.

### Seed e inicialização em Infrastructure

- `NoteKeeperSeeder` cria categorias e notas simples, sem checklist, somente quando não há notas nem categorias.
- `DatabaseInitializer` aplica migrations e executa o seed em Development.
- Em produção, migrations continuam explícitas e o seed não roda.
- **Alternativa descartada:** seed manual apenas. A Fase 5 exige que a aplicação suba pronta em banco vazio.

### Abertura padrão em notas

- A rota padrão passa a ser `{controller=Notes}/{action=Index}/{id?}`.
- A marca e o primeiro item da navegação apontam para notas; `HomeController.Index` redireciona para `/Notes` para preservar links antigos.
- **Alternativa descartada:** manter `Home` e redirecionar sempre. Acrescentaria uma requisição extra sem benefício.

### Filtro de categorias compacto com busca

- O filtro permanece um formulário GET com checkboxes `categoriaIds` e semântica OU; a seleção continua na URL.
- Cada categoria é um chip com checkbox acessível; ao selecionar, o chip muda de cor, exibe marca de seleção e é movido para o início da lista.
- O campo de busca filtra apenas categorias não selecionadas, sem diferenciar maiúsculas, minúsculas ou acentos; categorias já selecionadas permanecem visíveis e fixas no início.
- Quando a busca não encontra nenhuma categoria não selecionada e não há categorias selecionadas, exibe aviso próprio; o botão de limpar busca aparece apenas quando há texto.
- **Alternativa descartada:** busca no servidor com nova requisição. A lista de categorias é pequena e o filtro local em `site.js` mantém a resposta imediata sem alterar a semântica GET.

### Ícones nas ações

- Um sprite SVG único em `Views/Shared/_IconSprite.cshtml` centraliza os ícones; views referenciam símbolos com `<use>` e herdam a cor do texto.
- Os botões combinam ícone e rótulo; o botão somente de ícone de limpar busca mantém `aria-label`.
- O botão de tema usa um atributo em `<html>` (`data-theme-preference`) definido no script do `<head>` e CSS para mostrar apenas o ícone da preferência, evitando troca visível no carregamento.
- **Alternativa descartada:** biblioteca externa de ícones. O conjunto necessário é pequeno e o sprite local evita dependência e requisição extra.

### Editor de checklist com JavaScript mínimo

- O formulário usa uma linha-template e um script em `site.js` para adicionar, remover e reindexar linhas.
- Itens existentes continuam editáveis sem JavaScript; adicionar/remover linhas depende do script.
- **Alternativa descartada:** textarea com um item por linha. Seria mais simples, mas menos descobrível e não corresponde ao formato de checklist com checkboxes.

## Risks / Trade-offs

- **Desativar o checklist apaga itens ao salvar** → aviso visível no formulário e confirmação explícita no envio.
- **Model binding de linhas dinâmicas** → reindexação no JavaScript e teste com adicionar, remover e erro de validação.
- **Toggle com recarga completa da página** → aceito no MVP; o filtro é preservado e a fonte da verdade permanece no servidor.
- **Edições concorrentes da mesma nota** → última gravação vence; a sincronização por ID reduz toggles inválidos.
- **Flash de tema no carregamento** → script de tema no `<head>` antes do CSS.
- **`localStorage` indisponível** → fallback para o tema do sistema.
- **Contraste no tema escuro** → auditoria de cores fixas e teste visual em notas, categorias, formulários e alertas.
- **Post-its com descrições longas** → cards crescem; texto quebra e não é truncado.
- **Seed ou migrations falharem no startup** → restrito a Development; erro visível e processo manual documentado.
- **Sem testes automatizados** → checklist manual ampliado; xUnit permanece no roadmap pós-MVP.

## Migration Plan

1. Criar a migration `AddNoteChecklistItems` com a tabela, a FK em cascata e o índice `(NoteId, Ordem)`.
2. Aplicar a migration em Development; notas existentes permanecem sem checklist.
3. Aplicar migrations e seed automaticamente na inicialização em Development.
4. Em produção, aplicar migrations explicitamente; o seed não roda.
5. Rollback: executar o `Down` da migration, que remove somente `NoteChecklistItems`; nenhuma coluna existente de `Notes` é alterada.
6. Após a implementação e validação manual, atualizar PRD, TDD, README e arquivar a change para consolidar as specs.

## Open Questions

Nenhuma. As decisões de experiência foram confirmadas: toggle no post-it e no formulário, tema automático com botão manual, post-its coloridos por prioridade e seed sem checklists.
