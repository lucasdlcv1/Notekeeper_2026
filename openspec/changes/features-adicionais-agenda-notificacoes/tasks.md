# Tasks

## 1. Domínio e Application: Evento e antecedência

- [x] 1.1 Adicionar `DataEvento` (`DateOnly?`), `HoraEvento` (`TimeOnly?`) e `AvisoMinutosAntes` (`int?`) em `Note`, com a regra de que horário e antecedência exigem data; verificado pela compilação e pelo mapeamento nos serviços
- [x] 1.2 Acrescentar os campos de evento e antecedência em `NoteInput`, `NoteDto` e `NoteListItemDto`/equivalentes de listagem; verificado pela compilação e pela conferência dos valores no formulário e no post-it
- [x] 1.3 Validar em `NoteInputValidator`: horário sem data, antecedência sem data, antecedência fora de 5/15/30/60/1440 e opções inválidas, com mensagens em PT-BR; verificado por envios manuais inválidos
- [x] 1.4 Normalizar no `NoteService`: limpar horário e antecedência quando não houver data, preservar data/horário locais sem conversão de fuso e renovar `AtualizadoEm`; verificado pela criação, edição e remoção de evento
- [x] 1.5 Adicionar ao serviço e ao repositório o filtro por `dataInicio`/`dataFim` inclusivos combinado com `categoriaIds`, mantendo categorias em OU e período em E; verificado por consultas manuais com e sem categorias
- [x] 1.6 Adicionar consulta de notas ativas com evento em um intervalo de mês para o calendário; verificado pela exibição de notas nos dias corretos e pela ausência de notas sem evento/excluídas

## 2. Infrastructure: Schema, índice e migration

- [x] 2.1 Configurar em `NoteConfiguration` as colunas `DataEvento` (`date`), `HoraEvento` (`time(0)`) e `AvisoMinutosAntes` (`int`) opcionais e o índice `(IsDeleted, DataEvento)`; verificado pela compilação e pelo modelo do EF Core
- [x] 2.2 Gerar a migration `AddNoteEvent` com `dotnet ef migrations add` e revisar `Up`/`Down`; verificado pela inspeção da migration
- [x] 2.3 Aplicar a migration em Development e confirmar que notas existentes permanecem sem evento, horário e notificação; verificado pela listagem e pela consulta ao banco
- [x] 2.4 Confirmar que o seed continua criando notas sem evento e não duplica dados ao reiniciar; verificado pela execução em banco vazio e já populado

## 3. Web: Formulário, post-it e controller

- [x] 3.1 Adicionar `DataEvento`, `HoraEvento` e `AvisoMinutosAntes` em `NoteFormViewModel`, com opções fixas de antecedência; verificado pela compilação e pela renderização do formulário
- [x] 3.2 Adicionar seção "Evento" em `Views/Notes/_Form.cshtml` com data, horário opcional, select de antecedência e textos de ajuda sobre dia inteiro e 09:00; verificado nos formulários de criação e edição
- [x] 3.3 Implementar em `site.js` a dependência entre data, horário e antecedência, limpando/desabilitando os campos sem data e indicando dia inteiro sem horário; verificado manualmente
- [x] 3.4 Atualizar `NotesController.Create`/`Edit` (GET/POST) para carregar, validar e preservar os campos de evento e antecedência em erro de validação; verificado por criação, edição e erros manuais
- [x] 3.5 Exibir o evento no post-it de `Views/Notes/Index.cshtml` com data, horário ou "Dia inteiro" e ícone acessível; verificado visualmente nos dois temas
- [x] 3.6 Adicionar `dataInicio`/`dataFim` ao `NotesIndexViewModel` e ao `NotesController.Index`, refletindo o filtro aplicado e preservando os parâmetros no redirect do toggle de checklist; verificado pela URL e pelo toggle com filtro ativo
- [x] 3.7 Atualizar o filtro compacto em `Views/Notes/Index.cshtml` com campos de data inicial/final, validação de intervalo e comando "Limpar filtro" que remove categorias e datas; verificado manualmente

## 4. Web: Calendário mensal

- [x] 4.1 Criar `CalendarController.Index(int? ano, int? mes)` e view model com dias da grade, mês anterior/próximo/atual e notas agrupadas por data; verificado pela navegação entre meses
- [x] 4.2 Criar `Views/Calendar/Index.cshtml` com grade mensal começando na segunda-feira, destaque do mês atual, dias clicáveis e notas com horário/dia inteiro, título com fallback e prioridade; verificado visualmente nos dois temas
- [x] 4.3 Fazer o clique no dia abrir `/Notes?dataInicio=AAAA-MM-DD&dataFim=AAAA-MM-DD` e o clique na nota abrir sua edição; verificado manualmente
- [x] 4.4 Adicionar a aba "Calendário" à navegação principal com ícone, estado ativo e acesso por teclado; verificado em todas as telas
- [x] 4.5 Criar estilos responsivos do calendário em `wwwroot/css/site.css`, com rolagem/empilhamento em janelas pequenas; verificado com viewport reduzido

## 5. Web: Notificações no navegador

- [x] 5.1 Criar ViewComponent/DTO de lembretes no layout, renderizando em `application/json` as notas ativas com evento e antecedência, sem endpoint público; verificado pelo HTML e pela ausência de rota de API
- [x] 5.2 Adicionar botão de notificações na navbar com estados não suportado/negado/concedido, solicitação de permissão apenas por clique e persistência em `localStorage`; verificado nos três estados
- [x] 5.3 Implementar em `site.js` o cálculo do horário do aviso (`DataEvento + (HoraEvento ?? 09:00) - AvisoMinutosAntes`), a verificação ao carregar e periódica e o descarte de avisos vencidos há mais de 24 horas; verificado com evento próximo
- [x] 5.4 Implementar deduplicação em `localStorage` pela combinação nota/data/horário/antecedência e reagendamento ao alterar qualquer um desses campos; verificado por recarga e edição
- [x] 5.5 Exibir notificação do navegador quando permitido, com clique focando a janela e abrindo a nota ou o dia; verificado manualmente
- [x] 5.6 Exibir alerta visual na página como fallback, acessível e dispensável, quando a permissão não estiver concedida ou as notificações não estiverem ativas; verificado com permissão negada

## 6. Ícones, estilos e documentação

- [x] 6.1 Adicionar ao sprite `_IconSprite.cshtml` os ícones de calendário, sino e relógio necessários; verificado visualmente
- [x] 6.2 Ajustar `site.css` para evento no post-it, filtro de datas, calendário, botão de notificações e alerta de fallback, com contraste nos temas claro e escuro; verificado visualmente
- [x] 6.3 Atualizar o README com a nova fase, funcionalidades, migração e comportamento das notificações; verificado pela leitura
- [x] 6.4 Conferir PRD, TDD, proposal, design, specs e tasks coerentes com a implementação; verificado pela revisão e pelo `openspec validate`

## 7. Verificação da fase

- [x] 7.1 Executar `dotnet build NoteKeeper.slnx` e confirmar zero erros e zero avisos; registrar o resultado
- [x] 7.2 Executar o checklist manual do TDD para evento, filtro por data, calendário e notificações; registrar os resultados
- [x] 7.3 Confirmar que a aplicação continua server-rendered, sem API pública ou SPA, e que `git status` mostra apenas arquivos previstos
- [x] 7.4 Executar `openspec validate "features-adicionais-agenda-notificacoes" --strict` e `openspec validate --specs --strict`
- [x] 7.5 Revisar o diff final para garantir que não houve alteração acidental fora do escopo da change

## 8. Refinamento do filtro: visibilidade por espaço e aplicação automática

- [x] 8.1 Ordenar as categorias do filtro no servidor com selecionadas primeiro e demais mais recentes por `CriadoEm`; verificado com categorias criadas em sequência
- [x] 8.2 Ocultar por largura via JS as categorias não selecionadas que não cabem na barra, revelando-as pela busca e recalculando no resize; verificado com muitas categorias e em telas estreitas
- [x] 8.3 Aplicar o filtro automaticamente ao clicar em categoria e no Aplicar do mini-calendário (sem botão Filtrar com JS), preservando o texto de busca via `sessionStorage`; verificado no navegador com URL e lista atualizadas
- [x] 8.4 Atualizar PRD (RF17/RN18), TDD (§6.10/§6.11) e a spec delta de `notes` com o novo comportamento; verificado por leitura e `openspec validate --strict`

## Workflow follow-up

- Arquivar a change após a validação manual e o build limpo, consolidando as specs `agenda`, `notifications` e as alterações em `notes`.
- Verificar o resultado arquivado com `openspec validate --specs --strict`.
