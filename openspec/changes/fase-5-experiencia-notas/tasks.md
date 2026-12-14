# Tasks

## 1. Domínio e Application: Checklist

- [x] 1.1 Criar `NoteChecklistItem` em `NoteKeeper.Domain/Entities` e adicionar a coleção `Checklist` em `Note`; verificado pela compilação da solução
- [x] 1.2 Criar `ChecklistItemInput` e `ChecklistItemDto`, adicionar `Checklist` em `NoteInput` e `NoteDto`; verificado pela compilação e pelo mapeamento nos serviços
- [x] 1.3 Adicionar ao `NoteInputValidator` as regras de limite de 200 caracteres por item e de 50 itens por nota; verificado pela compilação e por mensagens de validação manuais
- [x] 1.4 Implementar no `NoteService` a normalização do checklist (trim, descarte de itens em branco, ordem pela posição), a criação, a substituição por sincronização de itens e o mapeamento para `NoteDto`; verificado pela compilação e pela revisão dos fluxos de criação e edição
- [x] 1.5 Adicionar `SetChecklistItemCompletedAsync` em `INoteService` e `NoteService`, atualizando o estado do item e a data de atualização da nota e retornando `false` para nota ou item inexistente; verificado pela compilação e pela revisão do fluxo de toggle

## 2. Infrastructure: Persistência e migration

- [x] 2.1 Criar `NoteChecklistItemConfiguration` com tabela `NoteChecklistItems`, `Texto` obrigatório de até 200 caracteres, FK em cascata para `Notes`, `Concluido` padrão `false` e índice `(NoteId, Ordem)`; verificado pela compilação e pela inspeção da configuração
- [x] 2.2 Expor `DbSet<NoteChecklistItem>` no `NoteKeeperDbContext` e configurar o relacionamento em `NoteConfiguration`; verificado pela compilação e pelo modelo do EF Core
- [x] 2.3 Atualizar `NoteRepository` para incluir o checklist em `GetAllAsync` e `GetByIdAsync`, usando `AsSplitQuery` e ordenação por `Ordem`; verificado pela compilação e pela consulta manual de uma nota com itens
- [x] 2.4 Gerar a migration `AddNoteChecklistItems` com `dotnet ef migrations add` e revisar a criação da tabela, FK e índice; verificado pela inspeção da migration e pela aplicação com `dotnet ef database update`
- [x] 2.5 Confirmar que notas existentes continuam carregando com checklist vazio e que nenhuma coluna de `Notes` foi alterada; verificado pela inspeção da migration e pela abertura manual da listagem em banco existente

## 3. Seed e inicialização

- [x] 3.1 Criar `NoteKeeperSeeder` em `NoteKeeper.Infrastructure/Persistence/Seed` com as categorias Trabalho, Pessoal e Estudos e cerca de seis notas simples com descrições, prioridades e categorias variadas, sem checklist; verificado pela execução em banco vazio e pela consulta aos dados criados
- [x] 3.2 Criar `DatabaseInitializer` para aplicar migrations pendentes e executar o seed em Development; verificado pela inicialização da aplicação em banco vazio
- [x] 3.3 Chamar o inicializador apenas em Development no `Program.cs`, mantendo produção sem migrations automáticas e sem seed; verificado pela leitura do fluxo de startup e por execução com ambiente diferente de Development
- [x] 3.4 Verificar a idempotência do seed reiniciando a aplicação e conferindo que categorias e notas não são duplicadas; verificado pela contagem antes e depois do reinício
- [x] 3.5 Atualizar o README sobre migrations e seed automáticos em Development e sobre a aplicação explícita em produção; verificado pela leitura do passo a passo de execução

## 4. Web: View models e controller

- [x] 4.1 Criar `ChecklistItemViewModel` e `ChecklistItemFormViewModel`; adicionar `Descricao`, `Checklist`, totais e percentual em `NoteListItemViewModel` e adicionar `UsarChecklist` e `Checklist` em `NoteFormViewModel`; verificado pela compilação e pela conferência dos valores calculados
- [x] 4.2 Atualizar `NotesController.Index` para mapear descrição, checklist e percentual; verificado pela renderização da listagem com e sem checklist
- [x] 4.3 Atualizar `Create` e `Edit` (GET/POST) para carregar e preservar o checklist, descartar os itens quando `UsarChecklist` estiver desmarcado e recarregar as categorias em erro de validação; verificado pela compilação e pelos fluxos manuais de criação, edição e erro
- [x] 4.4 Adicionar a ação `ToggleChecklistItem` somente por POST, com `[ValidateAntiForgeryToken]`, preservando os `categoriaIds` do filtro no redirect e respondendo `404` para nota ou item inexistente/excluído; verificado manualmente com toggle, filtro aplicado e requisição inválida
- [x] 4.5 Alterar a rota padrão para `{controller=Notes}/{action=Index}/{id?}` e fazer `HomeController.Index` redirecionar para notas; verificado pelo acesso a `/` e `/Home`

## 5. Views: Post-it e editor de checklist

- [x] 5.1 Atualizar `Views/Notes/Index.cshtml` para renderizar cada nota como post-it, com título ou fallback, descrição com quebras de linha, prioridade, categorias, data, checklist com checkboxes, barra de progresso, percentual e ações; verificado pela inspeção do HTML e pela navegação manual
- [x] 5.2 Atualizar `Views/Notes/_Form.cshtml` com o controle de ativação do checklist, aviso de remoção ao desativar, editor de itens com checkbox e texto, validação por item e limites visíveis; verificado pela abertura dos formulários de criação e edição e por erros de validação
- [x] 5.3 Implementar em `wwwroot/js/site.js` a adição, remoção e reindexação de linhas do checklist, incluindo o template de nova linha; verificado manualmente adicionando e removendo várias linhas e enviando o formulário
- [x] 5.4 Implementar em `wwwroot/css/site.css` o visual de post-it com fita, sombra, cantos retos e cores por prioridade, além de estilos de checklist concluído e barra de progresso; verificado visualmente nos temas claro e escuro
- [x] 5.5 Confirmar que notas sem checklist continuam simples, sem percentual ou barra, e que desativar o checklist e salvar remove os itens; verificado manualmente na listagem e na edição
- [x] 5.6 Confirmar que a validação de item acima de 200 caracteres e de mais de 50 itens exibe mensagem e preserva os dados digitados; verificado manualmente nos formulários

## 6. Tema e navegação

- [x] 6.1 Adicionar no `<head>` de `Views/Shared/_Layout.cshtml` o script de aplicação inicial do tema e o botão acessível de alternância `Sistema → Claro → Escuro` com persistência em `localStorage`; verificado pela troca de tema, recarga da página e navegação entre telas
- [x] 6.2 Implementar a reação a mudanças de `prefers-color-scheme` somente quando o estado for `Sistema` e o fallback para o tema do sistema quando `localStorage` não estiver disponível; verificado emulando a preferência do sistema nas ferramentas do navegador
- [x] 6.3 Remover cores fixas incompatíveis com o tema escuro em `_Layout.cshtml`, `Views/Categories/Index.cshtml`, `Views/Shared/_Layout.cshtml.css` e `wwwroot/css/site.css`, usando classes e variáveis do Bootstrap; verificado visualmente em notas, categorias, formulários, alertas e estados vazios
- [x] 6.4 Ajustar a marca e a navegação principal para Notas como primeiro item, manter Categorias e remover Início; verificado pela navegação a partir de todas as telas
- [x] 6.5 Confirmar que post-its, editor de checklist, filtro e ações permanecem utilizáveis em janela pequena nos dois temas; verificado com a janela redimensionada

## 7. Documentação

- [x] 7.1 Atualizar o PRD com o status da Fase 5, os requisitos de abertura em notas, post-it, checklist opcional, percentual, tema automático/manual e seed, incluindo regras de negócio e critérios de aceite; verificado pela leitura das seções alteradas
- [x] 7.2 Atualizar o TDD com o modelo `NoteChecklistItem`, os comportamentos de checklist, tema e seed/inicialização, riscos, status da Fase 5 e itens do checklist manual; verificado pela leitura das seções alteradas
- [x] 7.3 Atualizar o README com o status da Fase 5, roadmap, funcionalidades de post-it/checklist/tema e instruções de execução coerentes com o startup automático em Development; verificado pela leitura das seções alteradas
- [x] 7.4 Conferir que a change OpenSpec continua coerente com a implementação e que nenhuma decisão nova ficou fora dos artefatos; verificado pela revisão de `proposal.md`, `design.md`, specs e `tasks.md`

## 8. Verificação da fase

- [x] 8.1 Executar `dotnet build NoteKeeper.slnx` e confirmar zero erros e zero avisos; registrar o resultado
- [x] 8.2 Executar o checklist manual completo do TDD, incluindo abertura em notas, post-it com descrição, checklist opcional, percentual, toggle com filtro preservado, `404` em nota excluída, validação de limites, tema automático/manual e seed idempotente; registrar os resultados
- [x] 8.3 Confirmar que a aplicação continua server-rendered, sem API pública ou SPA, e que `git status` mostra apenas arquivos previstos; verificado por inspeção das rotas e do diff
- [x] 8.4 Executar `openspec validate "fase-5-experiencia-notas" --strict` e `openspec validate --specs --strict` e confirmar que tudo passa
- [x] 8.5 Revisar o diff final para garantir que não houve alteração acidental em `NoteKeeper.Domain`, `Application`, `Infrastructure` ou `Web` fora do escopo da change

## 9. Polimento de interface: ícones e filtro de categorias

- [x] 9.1 Criar o sprite SVG `Views/Shared/_IconSprite.cshtml` e incluir ícones nos botões de criar, salvar, cancelar, editar, excluir, filtrar, limpar filtro, adicionar/remover item de checklist, navegação e tema; verificado visualmente em Notas, Categorias e formulários
- [x] 9.2 Atualizar o tema para exibir somente o ícone da preferência atual por meio de `data-theme-preference` no `<html>`, sem flash ou múltiplos ícones; verificado no ciclo Sistema → Claro → Escuro
- [x] 9.3 Tornar o filtro de categorias compacto e transformar as opções em chips com checkbox acessível, alterando cor e exibindo marca de seleção ao marcar; verificado visualmente nos temas claro e escuro
- [x] 9.4 Implementar em `site.js` a busca de categorias sem diferenciar caixa ou acentos, filtrando apenas categorias não selecionadas, mantendo as selecionadas fixas no início e exibindo aviso quando não houver correspondência; verificado com categorias selecionadas e termos com e sem correspondência
- [x] 9.5 Confirmar que a seleção do filtro continua preservada na URL e no redirecionamento após aplicar o filtro e após o toggle de checklist; verificado com `categoriaIds` na URL e chip selecionado mantido
- [x] 9.6 Registrar a mudança nos artefatos da change e atualizar PRD, TDD e README; verificado pela leitura e pela validação OpenSpec
- [x] 9.7 Deixar as ações de editar, excluir e alternar tema somente com ícone, mantendo `aria-label` e `title` descritivos; verificado no HTML renderizado
- [x] 9.8 Ocultar editar/excluir até hover ou foco em telas desktop com mouse, mantendo as ações sempre visíveis em telas pequenas e dispositivos sem hover; verificado por CSS aplicado e emulação de largura

## Workflow follow-up

- Arquivar a change após a validação manual e o build limpo, consolidando as specs de `notes`, `theme` e `seed`.
- Verificar o resultado arquivado com `openspec validate --specs --strict`.

## Resultados da verificação

Verificação executada em 14/12/2026:

- `dotnet build NoteKeeper.slnx`: 0 erros e 0 avisos.
- `openspec validate "fase-5-experiencia-notas" --strict`: change válida; `openspec validate --specs --strict`: 2 specs principais válidas (as specs de `theme` e `seed` entram nas specs principais ao arquivar).
- Startup em Development com banco vazio: migrations aplicadas e seed criado com 3 categorias e 6 notas sem checklist; novo startup não duplicou registros.
- Startup em Production: aplicação iniciou sem acessar o banco, sem aplicar migrations e sem executar seed.
- Checklist: criação, edição, remoção de itens, sincronização por `Id`, descarte de item em branco, ordem, percentual arredondado e limites de 50 itens/200 caracteres validados; itens acima do limite exibem mensagem e preservam os dados digitados.
- Toggle no post-it: POST com antiforgery, filtro `categoriaIds` preservado no redirect, estado/percentual atualizados, `AtualizadoEm` renovado, `404` para nota ou item inexistente e para nota excluída; requisição sem token rejeitada.
- Tema: padrão `Sistema`, ciclo `Sistema → Claro → Escuro`, persistência em `localStorage`, recarga mantendo a escolha e ausência de erros de console; telas de notas conferidas visualmente nos temas claro e escuro.
- Editor de checklist: inclusão, remoção e reindexação de linhas em `site.js`, alternância do editor e aviso de remoção ao desativar com itens.
- Navegação: `/` e a marca abrem Notas; `/Home` redireciona para `/`; `Home/Error` responde normalmente; navegação mostra Notas e Categorias, sem Início.
- Banco de teste da verificação descartado ao final; permanece apenas o `NoteKeeperDb` de desenvolvimento.

Polimento de interface verificado em 14/12/2026:

- Build do projeto Web em pasta temporária (o processo de depuração em execução bloqueava `bin`): 0 erros e 0 avisos.
- Ícones renderizados nos botões de Notas, Categorias, criação/edição/exclusão, checklist, filtro e tema; sem erros de console.
- Filtro compacto: selecionar "Casa" mudou a cor do chip para azul com marca de seleção e fixou-o antes de "Carro"; busca "car" manteve "Casa" visível e "Carro" como correspondência; busca "zzz" manteve "Casa" fixa e ocultou "Carro"; aplicar o filtro preservou `categoriaIds=1002` na URL e o chip selecionado.
- Tema: botão exibiu somente o ícone correspondente em Escuro e Sistema, com troca imediata ao clicar; o rótulo permanece apenas em `aria-label`/`title`.
- Formulário de nova nota e página de categorias conferidos visualmente na versão compilada.
- Ações somente de ícone: editar e excluir não têm texto visível e mantêm `aria-label`/`title` descritivos em Notas e Categorias.
- Hover em desktop: com as regras de desktop ativas, editar/excluir de notas e categorias ficaram com opacidade 0 e `pointer-events: none` em repouso, passando a visíveis e clicáveis ao hover ou `focus-within`, voltando a ocultas ao sair. Em viewport de 420px de largura, as mesmas ações permaneceram visíveis e clicáveis sem hover.
