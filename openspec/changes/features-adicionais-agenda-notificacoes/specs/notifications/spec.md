# Spec Delta

## Purpose

Permite configurar, por nota com evento, se e com quanta antecedência o usuário deseja ser avisado, exibindo notificações do navegador enquanto a aplicação estiver aberta e um aviso visual na página como alternativa.

## ADDED Requirements

### Requirement: Antecedência de notificação por nota

O sistema SHALL permitir escolher, para cada nota com data de evento, uma antecedência de notificação entre as opções fixas: sem notificação, 5 minutos, 15 minutos, 30 minutos, 1 hora ou 1 dia antes. A antecedência SHALL ser opcional, SHALL exigir data de evento e SHALL ser removida quando o evento for removido.

#### Scenario: Nota sem notificação
- **WHEN** uma nota com evento é salva com a opção "Sem notificação" ou sem antecedência informada
- **THEN** o sistema grava a nota sem antecedência e ela não gera avisos

#### Scenario: Antecedência válida
- **WHEN** uma nota com evento é salva com uma das opções fixas de antecedência
- **THEN** o sistema grava a antecedência escolhida e agenda o aviso correspondente

#### Scenario: Antecedência sem evento
- **WHEN** uma nota é enviada com antecedência de notificação, mas sem data de evento
- **THEN** o sistema rejeita a operação com mensagem de validação e não grava a notificação

#### Scenario: Antecedência inválida
- **WHEN** uma nota é enviada com uma antecedência fora das opções permitidas
- **THEN** o sistema rejeita a operação com mensagem de validação e não grava alterações parciais

#### Scenario: Remoção do evento limpa a antecedência
- **WHEN** o usuário limpa a data de evento de uma nota que tinha notificação e salva
- **THEN** o sistema remove também a antecedência e a nota deixa de gerar avisos

#### Scenario: Alteração reagenda o aviso
- **WHEN** o usuário altera a data, o horário ou a antecedência de uma nota com notificação
- **THEN** o sistema considera o novo agendamento e um eventual aviso anterior não impede o novo aviso

---

### Requirement: Ativação e permissão de notificações no navegador

O sistema SHALL oferecer um controle acessível na interface para ativar notificações, solicitando permissão do navegador somente após ação explícita do usuário, persistindo a preferência e informando os estados disponível, negado e não suportado.

#### Scenario: Navegador sem suporte
- **WHEN** o navegador não oferece a Web Notifications API
- **THEN** o sistema informa que notificações do navegador não são suportadas e mantém o aviso visual na página como alternativa

#### Scenario: Permissão solicitada após clique
- **WHEN** o usuário aciona o controle de notificações e a permissão ainda não foi decidida
- **THEN** o sistema solicita a permissão do navegador e registra a preferência do usuário

#### Scenario: Permissão concedida
- **WHEN** o usuário concede a permissão de notificações
- **THEN** o sistema passa a exibir notificações do navegador para os avisos agendados e indica o estado ativo

#### Scenario: Permissão negada
- **WHEN** o usuário nega a permissão de notificações
- **THEN** o sistema informa o estado negado e exibe os avisos como alerta na própria página

#### Scenario: Preferência persistida
- **WHEN** o usuário ativa ou desativa notificações e recarrega a página
- **THEN** o sistema mantém a preferência escolhida em `localStorage`

#### Scenario: Sem permissão não dispara notificação do navegador
- **WHEN** a permissão do navegador não está concedida
- **THEN** o sistema não tenta exibir notificações do navegador e utiliza o aviso visual na página

---

### Requirement: Disparo de avisos enquanto a aplicação está aberta

O sistema SHALL verificar os avisos pendentes ao carregar a página e periodicamente enquanto a aplicação estiver aberta, disparando cada aviso quando o horário de referência do evento menos a antecedência for alcançado. Para eventos de dia inteiro, o horário de referência SHALL ser 09:00 no fuso local do navegador. Avisos vencidos há mais de 24 horas SHALL NOT ser exibidos retroativamente.

#### Scenario: Aviso dentro da janela
- **WHEN** o horário de referência menos a antecedência é alcançado com a aplicação aberta
- **THEN** o sistema dispara o aviso da nota uma única vez

#### Scenario: Evento de dia inteiro
- **WHEN** uma nota tem evento de dia inteiro com antecedência configurada e o horário calculado a partir de 09:00 locais é alcançado
- **THEN** o sistema dispara o aviso no horário calculado

#### Scenario: Aviso vencido há mais de 24 horas
- **WHEN** o horário do aviso está no passado há mais de 24 horas
- **THEN** o sistema não exibe o aviso retroativamente

#### Scenario: Sem antecedência não gera aviso
- **WHEN** uma nota com evento não possui antecedência configurada
- **THEN** o sistema não gera aviso para essa nota

#### Scenario: Nota excluída não gera aviso
- **WHEN** uma nota com evento e antecedência é excluída logicamente
- **THEN** o sistema deixa de considerar o aviso daquela nota

---

### Requirement: Deduplicação de avisos

O sistema SHALL identificar cada aviso pela combinação de nota, data do evento, horário do evento e antecedência, registrando o aviso já exibido em `localStorage` para impedir repetição do mesmo aviso.

#### Scenario: Mesmo aviso não se repete
- **WHEN** um aviso já foi exibido para uma nota, data, horário e antecedência
- **THEN** o sistema não exibe novamente esse mesmo aviso ao recarregar ou nas verificações seguintes

#### Scenario: Novo agendamento gera novo aviso
- **WHEN** a data, o horário ou a antecedência da nota é alterada
- **THEN** o sistema trata o novo agendamento como um aviso distinto e pode exibi-lo uma vez

#### Scenario: Armazenamento indisponível
- **WHEN** o `localStorage` não está disponível
- **THEN** o sistema continua funcionando com a melhor alternativa disponível, sem quebrar a página

---

### Requirement: Aviso visual na página como fallback

O sistema SHALL exibir o aviso como alerta visual na própria página quando a notificação do navegador não puder ser usada ou não estiver ativa, com indicação da nota e comando para dispensar o alerta.

#### Scenario: Fallback exibido
- **WHEN** um aviso vence e a permissão do navegador não está concedida ou as notificações não estão ativas
- **THEN** o sistema exibe um alerta na página com o título da nota (ou "(Sem título)"), o horário do evento e um botão para dispensar

#### Scenario: Alerta acessível
- **WHEN** o alerta visual é exibido
- **THEN** ele é anunciado por tecnologias assistivas, por exemplo com papel de alerta, e pode ser dispensado pelo teclado

#### Scenario: Dispensar alerta
- **WHEN** o usuário dispensa o alerta visual
- **THEN** o alerta é removido da página e o aviso correspondente permanece registrado como exibido

---

### Requirement: Interação com a notificação do navegador

O sistema SHALL exibir o título da nota (ou "(Sem título)"), o horário do evento e uma indicação de antecedência na notificação do navegador, e ao clicar na notificação SHALL focar a janela e abrir a nota ou a listagem filtrada do dia do evento.

#### Scenario: Conteúdo da notificação
- **WHEN** uma notificação do navegador é exibida
- **THEN** ela informa a nota e o horário do evento

#### Scenario: Clique abre a nota
- **WHEN** o usuário clica na notificação do navegador
- **THEN** o sistema foca a janela da aplicação e abre a nota correspondente ou a listagem filtrada pelo dia do evento
