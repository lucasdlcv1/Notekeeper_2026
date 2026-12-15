# Proposal

## Why

O NoteKeeper já cobre notas, categorias, post-its, checklist e tema, mas não permite associar uma nota a um compromisso. O usuário precisa de uma forma simples de registrar o dia e o horário de um evento, consultar as notas por data, visualizar os compromissos em um calendário mensal e ser lembrado antes do horário marcado.

As Fases 6 (homologação e aceite) e 7 (evolução pós-MVP) ficam adiadas. Esta entrega é a **Fase de features adicionais — Agenda, calendário e notificações**, posicionada logo após a Fase 5.

## What Changes

- Adicionar data e horário opcionais de evento em cada nota, com suporte a evento de dia inteiro quando o horário não for informado.
- Permitir uma antecedência de notificação por nota: sem notificação, 5, 15, 30 minutos, 1 hora ou 1 dia antes do evento.
- Exibir o evento nos post-its, com data e horário ou indicação de dia inteiro.
- Permitir filtrar a listagem de notas por um dia específico ou por um intervalo inclusivo, combinado com o filtro de categorias e preservado na URL.
- Adicionar a aba superior **Calendário**, com visão mensal começando na segunda-feira, navegação entre meses e notas nos dias agendados.
- Ao clicar em um dia no calendário, abrir a listagem de notas filtrada por aquela data.
- Adicionar notificações do navegador enquanto a aplicação estiver aberta, com permissão explícita do usuário, deduplicação do aviso e fallback de alerta na própria página.
- Atualizar PRD, TDD, README e as specs OpenSpec.
- Manter a entrega server-rendered, sem API pública, SPA, projeto separado de frontend ou testes automatizados nesta fase.

## Capabilities

### New Capabilities

- `agenda`: data e horário locais do evento na nota, evento de dia inteiro, filtro de notas por dia ou período e calendário mensal com acesso às notas do dia.
- `notifications`: antecedência configurável por nota, ativação da permissão do navegador, disparo de avisos com a aplicação aberta e fallback visual na página.

### Modified Capabilities

- `notes`: criação, edição, listagem e formulário de notas passam a carregar e exibir os campos de evento e antecedência; a página de notas combina o filtro de categorias com o filtro por data e a navegação principal inclui o Calendário.

## Impact

- **Domain:** novos campos `DataEvento`, `HoraEvento` e `AvisoMinutosAntes` em `Note`.
- **Application:** novos campos em `NoteInput`/`NoteDto`, validações de evento e antecedência, parâmetros de filtro por período no serviço e no repositório.
- **Infrastructure:** configuração EF das novas colunas, índice `(IsDeleted, DataEvento)` e migration `AddNoteEvent`.
- **Web:** formulário de nota, post-it, filtro compacto, `CalendarController`, views do calendário, navegação, botão de notificações, ViewComponent de lembretes, `site.js` e `site.css`.
- **Banco:** `Notes` recebe três colunas opcionais e um novo índice; nenhuma coluna existente é alterada e notas antigas permanecem sem evento e sem notificação.
- **Rotas:** nova rota de calendário (`/Calendar`) e novos parâmetros `dataInicio`/`dataFim` na listagem de notas.
- **Dependências:** nenhuma nova; permanecem .NET 10, ASP.NET Core MVC, EF Core 10 e Bootstrap 5.3.3.
- **Fora de escopo:** Web Push com aba ou navegador fechados, service worker, notificações por e-mail/SMS, eventos recorrentes, múltiplos eventos por nota, fuso horário por evento, integração com calendários externos, API/SPA e testes automatizados.
