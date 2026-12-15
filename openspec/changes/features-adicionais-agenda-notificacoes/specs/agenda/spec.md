# Spec Delta

## Purpose

Permite associar uma data e um horário opcional de evento a uma nota, filtrar as notas por dia ou período e visualizar os compromissos em um calendário mensal, começando na segunda-feira.

## ADDED Requirements

### Requirement: Evento da nota

O sistema SHALL permitir informar, opcionalmente, uma data de evento e um horário em cada nota, com no máximo um evento por nota e sem recorrência. A data representa um dia do calendário local; quando o horário não for informado, o evento SHALL ser tratado como dia inteiro.

#### Scenario: Evento com data e horário
- **WHEN** uma nota é criada ou editada com data e horário de evento válidos
- **THEN** o sistema grava a data e o horário informados e exibe o evento na listagem e no calendário

#### Scenario: Evento de dia inteiro
- **WHEN** uma nota é criada ou editada com data de evento e sem horário
- **THEN** o sistema grava o evento como dia inteiro, sem inventar um horário de exibição

#### Scenario: Horário sem data
- **WHEN** uma nota é enviada com horário de evento, mas sem data
- **THEN** o sistema rejeita a operação com mensagem de validação e não grava o evento

#### Scenario: Evento único por nota
- **WHEN** uma nota com evento é editada com outra data ou horário
- **THEN** o sistema substitui o evento anterior, mantendo no máximo um evento por nota

#### Scenario: Remoção do evento
- **WHEN** o usuário limpa a data do evento de uma nota
- **THEN** o sistema remove também o horário e a antecedência de notificação ao salvar

#### Scenario: Nota sem evento
- **WHEN** uma nota é criada ou mantida sem data de evento
- **THEN** o sistema mantém a nota válida, sem evento, sem horário e sem notificação

---

### Requirement: Filtro de notas por data

O sistema SHALL filtrar a listagem de notas por um dia específico ou por um intervalo inclusivo de datas de evento, combinando o período com o filtro de categorias e preservando os parâmetros na URL.

#### Scenario: Filtro por dia específico
- **WHEN** o usuário filtra a listagem com a mesma data inicial e final
- **THEN** o sistema exibe apenas notas ativas com evento naquele dia

#### Scenario: Filtro por intervalo
- **WHEN** o usuário filtra a listagem com data inicial anterior à final
- **THEN** o sistema exibe notas ativas com evento entre as duas datas, incluindo os limites

#### Scenario: Período aberto
- **WHEN** o usuário informa apenas a data inicial ou apenas a data final
- **THEN** o sistema aplica o limite informado e deixa o outro lado aberto

#### Scenario: Intervalo inválido
- **WHEN** o usuário informa data inicial posterior à data final
- **THEN** o sistema rejeita o filtro com mensagem de validação e mantém os valores digitados

#### Scenario: Combinação com categorias
- **WHEN** o usuário aplica categorias e período ao mesmo tempo
- **THEN** o sistema retorna notas que tenham pelo menos uma categoria selecionada **e** evento dentro do período

#### Scenario: Notas sem evento não aparecem
- **WHEN** existe filtro de data ativo
- **THEN** notas ativas sem data de evento não são exibidas

#### Scenario: Filtro preservado na URL
- **WHEN** o usuário aplica um filtro de data e categorias
- **THEN** a URL mantém `dataInicio`, `dataFim` e `categoriaIds`, e a interface reflete a seleção

#### Scenario: Limpar filtro
- **WHEN** o usuário aciona o comando de limpar filtro
- **THEN** o sistema remove categorias e datas e volta a exibir todas as notas ativas

---

### Requirement: Calendário mensal

O sistema SHALL oferecer uma página de calendário mensal server-rendered, começando a semana na segunda-feira, que exibe as notas ativas com evento nos dias correspondentes e permite navegar entre meses.

#### Scenario: Mês atual por padrão
- **WHEN** o usuário acessa o calendário sem informar ano e mês
- **THEN** o sistema exibe o mês atual

#### Scenario: Navegação entre meses
- **WHEN** o usuário aciona mês anterior, próximo ou atual
- **THEN** o sistema carrega o mês correspondente sem exigir JavaScript

#### Scenario: Semana começa na segunda-feira
- **WHEN** o calendário é exibido
- **THEN** as colunas da grade começam na segunda-feira e terminam no domingo

#### Scenario: Notas exibidas nos dias agendados
- **WHEN** existem notas ativas com evento no mês visualizado
- **THEN** cada nota aparece no dia da sua `DataEvento`, com horário ou indicação de dia inteiro e título com fallback "(Sem título)"

#### Scenario: Notas sem evento ou excluídas ficam ocultas
- **WHEN** o calendário é exibido
- **THEN** notas ativas sem evento e notas excluídas logicamente não aparecem em nenhum dia

#### Scenario: Clique no dia abre notas filtradas
- **WHEN** o usuário clica em um dia do calendário
- **THEN** o sistema abre a listagem de notas filtrada por aquele dia

#### Scenario: Clique na nota abre a edição
- **WHEN** o usuário clica em uma nota exibida no calendário
- **THEN** o sistema abre a edição daquela nota

#### Scenario: Calendário responsivo e legível
- **WHEN** o usuário acessa o calendário em janela pequena ou nos temas claro e escuro
- **THEN** a grade, os dias e as notas permanecem legíveis e utilizáveis

---

### Requirement: Navegação para o calendário

O sistema SHALL incluir a aba **Calendário** na navegação principal, com ícone próprio e acesso direto à visão mensal.

#### Scenario: Aba superior disponível
- **WHEN** o usuário navega pela aplicação
- **THEN** o sistema exibe a aba "Calendário" na navegação principal, ao lado de Notas e Categorias

#### Scenario: Aba indica a página atual
- **WHEN** o usuário está na página do calendário
- **THEN** a aba "Calendário" é identificada como ativa para tecnologias assistivas e visualmente

#### Scenario: Acesso por teclado
- **WHEN** o usuário navega pela navbar com teclado
- **THEN** consegue alcançar e acionar a aba Calendário
