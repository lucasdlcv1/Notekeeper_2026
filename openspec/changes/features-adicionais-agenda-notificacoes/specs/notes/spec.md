# Spec Delta

## MODIFIED Requirements

### Requirement: Criar nota

O sistema SHALL permitir criar uma nota com título e descrição opcionais, prioridade válida, zero ou mais categorias existentes, checklist opcional e dados opcionais de evento (data e horário) com antecedência de notificação opcional, gravando-a como ativa e devolvendo seu identificador.

#### Scenario: Criação com dados válidos
- **WHEN** uma nota é criada com título, descrição, prioridade e categorias válidas
- **THEN** o sistema grava a nota como ativa, associa as categorias informadas e devolve o identificador gerado

#### Scenario: Criação sem categorias
- **WHEN** uma nota é criada sem nenhuma categoria
- **THEN** o sistema grava a nota ativa com zero vínculos de categoria

#### Scenario: Criação com título e descrição vazios
- **WHEN** uma nota é criada com título e descrição vazios ou apenas com espaços
- **THEN** o sistema grava a nota com esses campos vazios e mantém a prioridade informada

#### Scenario: Criação com checklist
- **WHEN** uma nota é criada com itens de checklist
- **THEN** o sistema grava os itens na ordem informada e devolve o identificador gerado

#### Scenario: Criação com evento
- **WHEN** uma nota é criada com data de evento e, opcionalmente, horário e antecedência de notificação válidos
- **THEN** o sistema grava o evento e a antecedência informados

#### Scenario: Criação sem evento
- **WHEN** uma nota é criada sem data de evento
- **THEN** o sistema grava a nota ativa sem evento, sem horário e sem antecedência

#### Scenario: Criação com horário sem data
- **WHEN** uma nota é criada com horário de evento, mas sem data
- **THEN** o sistema rejeita a criação com mensagem de validação e não grava a nota

#### Scenario: Criação com antecedência sem evento
- **WHEN** uma nota é criada com antecedência de notificação, mas sem data de evento
- **THEN** o sistema rejeita a criação com mensagem de validação e não grava a nota

---

### Requirement: Editar nota

O sistema SHALL permitir editar uma nota ativa, carregando seus valores atuais — incluindo evento e antecedência —, atualizando os campos e substituindo o conjunto de vínculos pelo informado.

#### Scenario: Formulário carrega os dados atuais
- **WHEN** a edição de uma nota ativa é solicitada
- **THEN** o sistema retorna título, descrição, prioridade, datas, categorias atualmente vinculadas, evento e antecedência de notificação

#### Scenario: Edição altera os campos
- **WHEN** uma nota ativa é editada com dados válidos
- **THEN** o sistema grava as alterações, renova a data de atualização e preserva a data de criação

#### Scenario: Edição substitui o conjunto de categorias
- **WHEN** uma nota é editada com um conjunto diferente de categorias
- **THEN** o conjunto salvo passa a ser exatamente o informado, removendo vínculos que não foram selecionados

#### Scenario: Edição remove todas as categorias
- **WHEN** uma nota é editada sem nenhuma categoria selecionada
- **THEN** o sistema remove todos os vínculos e mantém a nota ativa

#### Scenario: Edição do evento
- **WHEN** uma nota com evento é editada com nova data, horário ou antecedência
- **THEN** o sistema substitui o evento e a antecedência anteriores e renova a data de atualização

#### Scenario: Edição remove o evento
- **WHEN** uma nota com evento é editada com a data de evento em branco
- **THEN** o sistema remove também o horário e a antecedência de notificação

#### Scenario: Edição de nota inexistente ou excluída
- **WHEN** a edição é solicitada para uma nota inexistente ou excluída logicamente
- **THEN** o sistema informa que a nota não foi encontrada e não altera dados

---

### Requirement: Listar notas

O sistema SHALL listar somente notas ativas, em ordem decrescente de criação, incluindo descrição, prioridade, categorias, data de criação, checklist e, quando houver, data e horário do evento.

#### Scenario: Lista apenas notas ativas
- **WHEN** a lista de notas é consultada
- **THEN** o sistema retorna apenas notas não excluídas

#### Scenario: Ordem por criação decrescente
- **WHEN** existem notas com datas de criação diferentes
- **THEN** o sistema retorna primeiro as notas mais recentes

#### Scenario: Lista inclui dados de exibição
- **WHEN** a lista de notas é consultada
- **THEN** cada nota inclui sua descrição, prioridade, categorias, data de criação, checklist e, quando houver, evento

#### Scenario: Filtro por período não altera a ordenação
- **WHEN** a lista é filtrada por data de evento
- **THEN** as notas continuam ordenadas por criação decrescente

---

### Requirement: Página de notas

O sistema SHALL exibir uma página server-rendered com as notas ativas em post-its, mostrando título (ou "(Sem título)" quando vazio), descrição, prioridade, categorias, data de criação em hora local e, quando houver, o evento com data e horário ou indicação de dia inteiro, na ordem de criação decrescente.

#### Scenario: Lista exibe notas ativas
- **WHEN** o usuário acessa a página de notas
- **THEN** o sistema lista apenas notas não excluídas, com título, descrição, prioridade, categorias, data de criação em hora local e evento quando houver

#### Scenario: Ordem por criação decrescente
- **WHEN** existem notas com datas de criação diferentes
- **THEN** o sistema exibe primeiro as notas mais recentes

#### Scenario: Título vazio usa fallback
- **WHEN** uma nota sem título é exibida na listagem, no calendário ou na confirmação de exclusão
- **THEN** o sistema mostra "(Sem título)" no lugar do título

#### Scenario: Descrição é exibida no post-it
- **WHEN** uma nota ativa possui descrição
- **THEN** o sistema exibe a descrição no post-it, preservando quebras de linha e sem truncar o conteúdo

#### Scenario: Prioridade é destacada no post-it
- **WHEN** uma nota é exibida na listagem
- **THEN** o post-it usa um destaque visual correspondente à prioridade Baixa, Média ou Alta

#### Scenario: Evento é exibido no post-it
- **WHEN** uma nota ativa possui data de evento
- **THEN** o post-it exibe a data e o horário do evento ou a indicação de dia inteiro quando não houver horário

#### Scenario: Nota sem evento
- **WHEN** uma nota ativa não possui data de evento
- **THEN** o post-it não exibe informações de evento nem de notificação

#### Scenario: Lista vazia exibe estado vazio
- **WHEN** o usuário acessa a página de notas e não há notas cadastradas
- **THEN** o sistema exibe uma mensagem de estado vazio com um comando para criar a primeira nota

#### Scenario: Filtro sem resultados exibe estado vazio
- **WHEN** o usuário aplica um filtro e nenhuma nota corresponde à seleção
- **THEN** o sistema informa que não há notas para o filtro e oferece um comando para limpar a seleção e os filtros de data

#### Scenario: Ausência de categorias é explicada
- **WHEN** o usuário acessa a página de notas e não há categorias cadastradas
- **THEN** o sistema exibe um aviso com um comando para criar categorias, sem impedir a listagem das notas

---

### Requirement: Formulário de nota

O sistema SHALL oferecer um formulário server-rendered para criar e editar notas com título, descrição, prioridade, zero ou mais categorias, checklist opcional e seção de evento com data, horário opcional e antecedência de notificação, carregando os valores atuais na edição e preservando os dados digitados quando houver erro de validação.

#### Scenario: Criação carrega valores padrão
- **WHEN** o usuário abre o formulário de criação
- **THEN** o sistema exibe os campos vazios, a prioridade padrão "Média", as categorias disponíveis, o checklist desativado e a seção de evento sem data, horário ou notificação

#### Scenario: Edição carrega os dados atuais
- **WHEN** o usuário abre a edição de uma nota ativa
- **THEN** o sistema preenche título, descrição, prioridade, as categorias atualmente vinculadas, o checklist quando houver itens, e o evento com data, horário e antecedência quando existirem

#### Scenario: Criação válida
- **WHEN** o usuário envia o formulário de criação com dados válidos
- **THEN** o sistema grava a nota, exibe uma mensagem de sucesso e volta para a listagem

#### Scenario: Edição válida
- **WHEN** o usuário envia o formulário de edição com dados válidos
- **THEN** o sistema grava as alterações, exibe uma mensagem de sucesso e volta para a listagem

#### Scenario: Erro preserva os dados digitados
- **WHEN** uma criação ou edição falha na validação
- **THEN** o sistema devolve o formulário com as mensagens de erro, os valores já digitados, os itens de checklist e os dados de evento e antecedência informados

#### Scenario: Limites dos campos são validados
- **WHEN** o usuário informa título acima de 120 caracteres ou descrição acima de 4.000 caracteres
- **THEN** o sistema rejeita a operação e exibe a mensagem de validação correspondente no formulário

#### Scenario: Categorias opcionais
- **WHEN** o usuário envia o formulário sem marcar nenhuma categoria
- **THEN** o sistema grava a nota com zero vínculos e mantém a nota ativa

#### Scenario: Ativação do checklist
- **WHEN** o usuário ativa o checklist no formulário
- **THEN** o sistema exibe o editor de itens com a opção de adicionar e remover linhas

#### Scenario: Desativação do checklist
- **WHEN** o usuário desativa o checklist de uma nota com itens
- **THEN** o sistema exibe um aviso de que os itens serão removidos ao salvar

#### Scenario: Adição e remoção de itens
- **WHEN** o usuário adiciona ou remove linhas de checklist
- **THEN** o formulário reflete a quantidade e a ordem dos itens antes de salvar

#### Scenario: Horário e antecedência dependem da data
- **WHEN** o usuário deixa a data de evento vazia no formulário
- **THEN** o sistema desabilita ou limpa horário e antecedência e só aceita os campos quando há data

#### Scenario: Evento de dia inteiro no formulário
- **WHEN** o usuário informa data de evento e deixa o horário vazio
- **THEN** o formulário indica que o evento será de dia inteiro e informa que o aviso, se configurado, usa 09:00 como referência

---

### Requirement: Filtro de categorias na página de notas

O sistema SHALL permitir filtrar a página de notas por categorias (checkboxes, envio GET, semântica OU combinada em E com o período), com comando para limpar categorias e datas. Com JavaScript, o filtro SHALL ser aplicado automaticamente a cada clique, preservando a busca; sem busca, SHALL ficar visíveis apenas as selecionadas e as mais recentes que couberem no espaço, com as demais reveladas pela pesquisa.

#### Scenario: Filtro por uma categoria
- **WHEN** o usuário marca uma categoria e envia o filtro
- **THEN** o sistema exibe apenas notas ativas vinculadas àquela categoria

#### Scenario: Filtro por várias categorias usa semântica OU
- **WHEN** o usuário marca duas ou mais categorias e envia o filtro
- **THEN** o sistema exibe notas ativas vinculadas a pelo menos uma das categorias selecionadas

#### Scenario: Nenhuma categoria selecionada
- **WHEN** o usuário envia o filtro sem marcar categorias e sem período
- **THEN** o sistema exibe todas as notas ativas

#### Scenario: Categorias combinadas com período
- **WHEN** o usuário marca categorias e informa datas de evento
- **THEN** o sistema exibe notas que tenham pelo menos uma das categorias selecionadas e evento dentro do período informado

#### Scenario: Limpar filtro
- **WHEN** o usuário aciona o comando de limpar filtro
- **THEN** o sistema remove categorias e datas, restaura a lista completa e desmarca checkboxes e campos de data

#### Scenario: Seleção refletida na interface
- **WHEN** a página é carregada com um filtro aplicado
- **THEN** o sistema mantém as categorias selecionadas marcadas nos checkboxes e as datas preenchidas no filtro

#### Scenario: Filtro preservado no toggle de checklist
- **WHEN** o usuário alterna um item de checklist com categorias e datas aplicadas
- **THEN** o redirecionamento preserva `categoriaIds`, `dataInicio` e `dataFim` e o filtro continua aplicado

#### Scenario: Intervalo inválido no filtro
- **WHEN** o usuário informa data inicial posterior à data final
- **THEN** o sistema exibe mensagem de validação e mantém os valores digitados

#### Scenario: Algumas categorias visíveis conforme o espaço
- **WHEN** a página de notas é exibida sem busca e há mais categorias do que cabe na barra de filtros
- **THEN** ficam visíveis as categorias selecionadas e as mais recentes que couberem no espaço disponível, e as demais permanecem ocultas até serem pesquisadas

#### Scenario: Categoria oculta revelada pela busca
- **WHEN** o usuário digita na busca de categorias um título que corresponde a uma categoria oculta por falta de espaço
- **THEN** apenas as correspondências (e as selecionadas) ficam visíveis, e limpar a busca restaura a exibição por espaço

#### Scenario: Aplicação automática ao clicar
- **WHEN** o usuário marca ou desmarca uma categoria com JavaScript ativo
- **THEN** o filtro é enviado e aplicado automaticamente, sem exigir o botão Filtrar, e o texto digitado na busca é preservado após o recarregamento

---

### Requirement: Navegação e responsividade das telas de notas

O sistema SHALL abrir diretamente na página de notas, incluí-la como primeiro item da navegação principal, oferecer a aba Calendário ao lado de Notas e Categorias e manter listagem, filtro de categorias e datas, post-its, checklist, calendário e formulários utilizáveis em janelas pequenas, entregando apenas páginas HTML server-rendered com JSON de lembretes embutido para uso interno do cliente, sem endpoints JSON de API.

#### Scenario: Link de navegação para notas
- **WHEN** o usuário navega pela aplicação
- **THEN** o sistema oferece o link "Notas" como primeiro item da navegação principal, levando à página de notas

#### Scenario: Abertura padrão na seção de notas
- **WHEN** o usuário acessa a URL raiz da aplicação
- **THEN** o sistema exibe a página de notas

#### Scenario: Marca leva para notas
- **WHEN** o usuário aciona a marca NoteKeeper
- **THEN** o sistema abre a página de notas

#### Scenario: Navegação entre notas, calendário e categorias
- **WHEN** o usuário navega pela aplicação
- **THEN** o sistema oferece acesso às telas de notas, calendário e categorias

#### Scenario: Uso em janela pequena
- **WHEN** o usuário acessa as telas de notas em uma janela pequena
- **THEN** a listagem, o filtro, os post-its, o checklist, os formulários e as ações permanecem utilizáveis e adaptados ao espaço disponível

#### Scenario: Respostas server-rendered
- **WHEN** o usuário acessa qualquer rota de notas ou do calendário
- **THEN** o sistema responde com uma página HTML renderizada no servidor, sem contrato JSON público de API
