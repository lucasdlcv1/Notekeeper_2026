# Design

## Context

Ver `proposal.md` — Why. As Fases 0–5 entregaram domínio, persistência, CRUD de categorias, interface de notas com filtro OU, post-its, checklist, tema e seed. O projeto é ASP.NET Core MVC com Razor Views, Bootstrap 5.3.3, EF Core 10 e FluentValidation 12, sem API pública, SPA ou autenticação.

A Fase de features adicionais acrescenta uma agenda simples, um calendário mensal server-rendered e notificações no navegador. As Fases 6 e 7 ficam adiadas.

## Goals / Non-Goals

**Goals:**

- Representar data e horário opcionais de um evento por nota, com dia inteiro quando não houver horário.
- Permitir filtrar notas por dia específico ou intervalo inclusivo, combinando com categorias.
- Exibir os eventos em um calendário mensal começando na segunda-feira e abrir as notas filtradas ao clicar em um dia.
- Oferecer notificações por nota com antecedência fixa e aviso visual na página como alternativa.
- Manter controllers finos, sem acesso a `DbContext` ou entidades de domínio na Web.
- Preservar a entrega server-rendered, sem API pública, SPA ou dependências externas de calendário.

**Non-Goals:**

- Web Push com aba ou navegador fechados, service worker e notificações por e-mail/SMS.
- Eventos recorrentes, múltiplos eventos por nota ou fuso horário por evento.
- Integração com Google Agenda, Outlook ou arquivos ICS.
- Busca textual, paginação ou ordenação configurável.
- Testes automatizados nesta fase.

## Decisions

### Data/horário local do evento

- `DataEvento` é `DateOnly?` e `HoraEvento` é `TimeOnly?`, persistidos como `date` e `time(0)`.
- `HoraEvento` nulo com `DataEvento` preenchido representa um evento de dia inteiro.
- Horário sem data é rejeitado; antecedência sem evento também.
- O evento é uma data de calendário local, não um instante UTC; por isso não passa por conversão de fuso. As datas de auditoria (`CriadoEm`/`AtualizadoEm`) continuam em UTC.
- **Alternativa descartada:** armazenar um único `DateTime` UTC. O horário de verão e a conversão de fuso poderiam deslocar o dia do evento e o agrupamento no calendário.

### Evento único e sem recorrência

- Cada nota tem no máximo um evento. Alterar a data/hora substitui o evento anterior.
- Limpar a data remove horário e antecedência.
- **Alternativa descartada:** recorrência e múltiplos eventos por nota. Aumentariam o modelo, o calendário e o agendador de notificações sem necessidade confirmada.

### Antecedência fixa por nota

- `AvisoMinutosAntes` aceita `5`, `15`, `30`, `60` ou `1440`; nulo significa sem notificação.
- A escolha é feita no formulário da nota e só fica disponível quando há data de evento.
- Para eventos de dia inteiro, o horário de referência do aviso é **09:00 locais**.
- Alterar data, horário ou antecedência reagenda o aviso.
- **Alternativa descartada:** campo livre em minutos e preferência global. As opções fixas cobrem os casos esperados e mantêm o formulário simples; a antecedência por nota dá controle sem criar uma tela de configurações.

### Filtro por data inclusivo

- A listagem aceita `dataInicio` e `dataFim` como datas locais.
- Os limites são inclusivos; limites iguais representam um dia específico e um único limite funciona como período aberto naquele lado.
- `dataInicio > dataFim` gera erro de validação.
- Categorias continuam em OU; o período entra em E com elas. Notas sem evento não aparecem quando o filtro de data está ativo.
- A URL preserva categorias e datas; o redirect do toggle de checklist repete os parâmetros e "Limpar filtro" remove ambos.
- **Alternativa descartada:** um único parâmetro `data` para dia específico. Os dois limites cobrem dia e intervalo com a mesma semântica e simplificam a montagem de links do calendário.

### Calendário mensal server-rendered

- `CalendarController.Index(int? ano, int? mes)` renderiza a grade do mês, começando na segunda-feira.
- Sem parâmetros, abre o mês atual; links GET navegam para mês anterior, próximo e atual.
- Cada célula exibe o dia e as notas ativas com evento naquela data, com horário ou "Dia inteiro", título com fallback e indicador de prioridade.
- Clicar no dia abre `/Notes?dataInicio=AAAA-MM-DD&dataFim=AAAA-MM-DD`; clicar em uma nota abre sua edição.
- Notas sem evento e notas excluídas não aparecem.
- **Alternativa descartada:** biblioteca JavaScript de calendário. A grade mensal é pequena, a navegação por links mantém o padrão server-rendered e evita dependência adicional.

### Notificações com a aplicação aberta

- O layout inclui um botão de sino na navbar para ativar/desativar notificações; a permissão do navegador é solicitada somente após clique explícito e a preferência fica em `localStorage`.
- Um ViewComponent renderiza no layout um JSON com as notas que possuem evento e antecedência. Não é um endpoint público de API.
- `site.js` calcula o horário do aviso como `DataEvento + (HoraEvento ?? 09:00) - AvisoMinutosAntes`, no fuso local do navegador.
- O aviso é disparado ao carregar a página e em verificação periódica; o mesmo aviso é identificado por nota, data, horário e antecedência e registrado em `localStorage`, evitando repetição.
- Se a permissão estiver concedida, usa a Web Notifications API; ao clicar, foca a janela e abre a nota ou a listagem filtrada do dia.
- Se a permissão estiver negada/indisponível, o aviso aparece como alerta na página, acessível e dispensável.
- Avisos vencidos há mais de 24 horas não são exibidos retroativamente.
- **Alternativa descartada:** Web Push com service worker, VAPID e worker no servidor. Atenderia à aba fechada, mas adiciona tabela de inscrições, pacote externo e infraestrutura de push; fica registrado no roadmap futuro.

## Risks / Trade-offs

- **Notificação depende da aplicação aberta** → comportamento documentado; Web Push fica para o futuro.
- **Permissão negada** → fallback na página e estado visível no botão de notificações.
- **Deduplicação no navegador** → limpar `localStorage` pode repetir avisos; aceito para aplicação local de usuário único.
- **Data/horário local sem fuso** → não cobre usuários em fusos diferentes; coerente com o escopo local.
- **Dia inteiro sem hora** → referência fixa às 09:00 locais para o aviso; documentada no formulário e nas specs.
- **Calendário em telas pequenas** → células compactas, rolagem/empilhamento e validação visual nos dois temas.
- **ViewComponent de lembretes em todas as páginas** → consulta adicional apoiada pelo índice `(IsDeleted, DataEvento)`, restrita a notas com evento e antecedência.

## Migration Plan

1. Criar a migration `AddNoteEvent` adicionando `DataEvento`, `HoraEvento` e `AvisoMinutosAntes` opcionais e o índice `(IsDeleted, DataEvento)`.
2. Aplicar em Development; notas existentes permanecem sem evento e sem notificação.
3. Atualizar o modelo de leitura, as validações e o formulário.
4. Implementar filtro por data, calendário e notificações.
5. Rollback: executar o `Down` da migration, que remove apenas as colunas e o índice novos.

## Open Questions

Nenhuma. As decisões confirmadas foram: fase adicional com Fases 6 e 7 adiadas; data opcional e horário opcional com dia inteiro; filtro por dia ou intervalo; clique no dia abre Notas filtradas; semana começando na segunda-feira; notificações no navegador com a aplicação aberta; antecedência fixa por nota; evento único, sem recorrência.
