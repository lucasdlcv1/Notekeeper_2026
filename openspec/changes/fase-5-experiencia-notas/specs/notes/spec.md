# Spec Delta

## MODIFIED Requirements

### Requirement: Criar nota

O sistema SHALL permitir criar uma nota com título e descrição opcionais, prioridade válida, zero ou mais categorias existentes e checklist opcional, gravando-a como ativa e devolvendo seu identificador.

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
- **THEN** o sistema grava a nota com os itens na ordem informada e seus estados de conclusão

#### Scenario: Criação sem checklist
- **WHEN** uma nota é criada sem ativar o checklist
- **THEN** o sistema grava a nota ativa sem itens de checklist

---

### Requirement: Editar nota

O sistema SHALL permitir editar uma nota ativa, carregando seus valores atuais, categorias e checklist, atualizando os campos e substituindo os conjuntos de vínculos e itens pelo informado.

#### Scenario: Formulário carrega os dados atuais
- **WHEN** a edição de uma nota ativa é solicitada
- **THEN** o sistema retorna título, descrição, prioridade, datas, categorias e checklist atualmente vinculados

#### Scenario: Edição altera os campos
- **WHEN** uma nota ativa é editada com dados válidos
- **THEN** o sistema grava as alterações, renova a data de atualização e preserva a data de criação

#### Scenario: Edição substitui o conjunto de categorias
- **WHEN** uma nota é editada com um conjunto diferente de categorias
- **THEN** o conjunto salvo passa a ser exatamente o informado, removendo vínculos que não foram selecionados

#### Scenario: Edição remove todas as categorias
- **WHEN** uma nota é editada sem nenhuma categoria selecionada
- **THEN** o sistema remove todos os vínculos e mantém a nota ativa

#### Scenario: Edição substitui o checklist
- **WHEN** uma nota é editada com um conjunto diferente de itens de checklist
- **THEN** o conjunto salvo passa a ser exatamente o informado, preservando a ordem e o estado de conclusão

#### Scenario: Edição remove o checklist
- **WHEN** uma nota é editada sem ativar o checklist
- **THEN** o sistema remove todos os itens de checklist e mantém a nota ativa

#### Scenario: Edição de nota inexistente ou excluída
- **WHEN** a edição é solicitada para uma nota inexistente ou excluída logicamente
- **THEN** o sistema informa que a nota não foi encontrada e não altera dados

---

### Requirement: Consultar nota por identificador

O sistema SHALL retornar uma nota ativa com suas categorias e seu checklist ao consultá-la por identificador.

#### Scenario: Nota ativa é retornada
- **WHEN** uma nota ativa é consultada pelo seu identificador
- **THEN** o sistema retorna os dados da nota, as categorias vinculadas e o checklist

#### Scenario: Nota inexistente ou excluída não é retornada
- **WHEN** uma nota inexistente ou excluída logicamente é consultada pelo identificador
- **THEN** o sistema não retorna a nota

---

### Requirement: Listar notas

O sistema SHALL listar somente notas ativas, em ordem decrescente de criação, incluindo descrição, prioridade, categorias, data de criação e checklist.

#### Scenario: Lista apenas notas ativas
- **WHEN** a lista de notas é consultada
- **THEN** o sistema retorna apenas notas não excluídas

#### Scenario: Ordem por criação decrescente
- **WHEN** existem notas com datas de criação diferentes
- **THEN** o sistema retorna primeiro as notas mais recentes

#### Scenario: Lista inclui dados de exibição
- **WHEN** a lista de notas é consultada
- **THEN** cada nota inclui sua descrição, prioridade, categorias, data de criação e checklist

---

### Requirement: Auditoria de datas da nota

O sistema SHALL registrar criação e atualização em UTC, definindo ambas na criação e renovando apenas a atualização em edições, exclusões lógicas e alterações de checklist.

#### Scenario: Criação define as duas datas
- **WHEN** uma nota é criada
- **THEN** o sistema registra a mesma data UTC em criação e atualização

#### Scenario: Edição renova apenas a atualização
- **WHEN** uma nota é editada
- **THEN** o sistema renova a data de atualização e preserva a data de criação

#### Scenario: Exclusão lógica renova a atualização
- **WHEN** uma nota é excluída logicamente
- **THEN** o sistema renova a data de atualização e preserva a data de criação

#### Scenario: Toggle de checklist renova a atualização
- **WHEN** um item de checklist é marcado ou desmarcado
- **THEN** o sistema renova a data de atualização da nota e preserva a data de criação

#### Scenario: Datas são retornadas em UTC
- **WHEN** os dados de uma nota são retornados pelo sistema
- **THEN** as datas de criação e atualização estão em UTC

---

### Requirement: Página de notas

O sistema SHALL exibir uma página server-rendered com as notas ativas em post-its, mostrando título (ou "(Sem título)" quando vazio), descrição, prioridade, categorias e data de criação em hora local, na ordem de criação decrescente.

#### Scenario: Lista exibe notas ativas
- **WHEN** o usuário acessa a página de notas
- **THEN** o sistema lista apenas notas não excluídas, com título, descrição, prioridade, categorias e data de criação em hora local

#### Scenario: Ordem por criação decrescente
- **WHEN** existem notas com datas de criação diferentes
- **THEN** o sistema exibe primeiro as notas mais recentes

#### Scenario: Título vazio usa fallback
- **WHEN** uma nota sem título é exibida na listagem ou na confirmação de exclusão
- **THEN** o sistema mostra "(Sem título)" no lugar do título

#### Scenario: Descrição é exibida no post-it
- **WHEN** uma nota ativa possui descrição
- **THEN** o sistema exibe a descrição no post-it, preservando quebras de linha e sem truncar o conteúdo

#### Scenario: Prioridade é destacada no post-it
- **WHEN** uma nota é exibida na listagem
- **THEN** o post-it usa um destaque visual correspondente à prioridade Baixa, Média ou Alta

#### Scenario: Lista vazia exibe estado vazio
- **WHEN** o usuário acessa a página de notas e não há notas cadastradas
- **THEN** o sistema exibe uma mensagem de estado vazio com um comando para criar a primeira nota

#### Scenario: Filtro sem resultados exibe estado vazio
- **WHEN** o usuário aplica um filtro e nenhuma nota corresponde à seleção
- **THEN** o sistema informa que não há notas para o filtro e oferece um comando para limpar a seleção

#### Scenario: Ausência de categorias é explicada
- **WHEN** o usuário acessa a página de notas e não há categorias cadastradas
- **THEN** o sistema exibe um aviso com um comando para criar categorias, sem impedir a listagem das notas

---

### Requirement: Formulário de nota

O sistema SHALL oferecer um formulário server-rendered para criar e editar notas com título, descrição, prioridade, zero ou mais categorias e checklist opcional, carregando os valores atuais na edição e preservando os dados digitados quando houver erro de validação.

#### Scenario: Criação carrega valores padrão
- **WHEN** o usuário abre o formulário de criação
- **THEN** o sistema exibe os campos vazios, a prioridade padrão "Média", as categorias disponíveis e o checklist desativado

#### Scenario: Edição carrega os dados atuais
- **WHEN** o usuário abre a edição de uma nota ativa
- **THEN** o sistema preenche título, descrição, prioridade, as categorias atualmente vinculadas e o checklist quando houver itens

#### Scenario: Criação válida
- **WHEN** o usuário envia o formulário de criação com dados válidos
- **THEN** o sistema grava a nota, exibe uma mensagem de sucesso e volta para a listagem

#### Scenario: Edição válida
- **WHEN** o usuário envia o formulário de edição com dados válidos
- **THEN** o sistema grava as alterações, exibe uma mensagem de sucesso e volta para a listagem

#### Scenario: Erro preserva os dados digitados
- **WHEN** uma criação ou edição falha na validação
- **THEN** o sistema devolve o formulário com as mensagens de erro, os valores já digitados e os itens de checklist informados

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

---

### Requirement: Navegação e responsividade das telas de notas

O sistema SHALL abrir diretamente na página de notas, incluí-la como primeiro item da navegação principal e manter listagem, filtro, post-its, checklist e formulários utilizáveis em janelas pequenas, entregando apenas páginas HTML server-rendered, sem endpoints JSON de API.

#### Scenario: Link de navegação para notas
- **WHEN** o usuário navega pela aplicação
- **THEN** o sistema oferece o link "Notas" como primeiro item da navegação principal, levando à página de notas

#### Scenario: Abertura padrão na seção de notas
- **WHEN** o usuário acessa a URL raiz da aplicação
- **THEN** o sistema exibe a página de notas

#### Scenario: Marca leva para notas
- **WHEN** o usuário aciona a marca NoteKeeper
- **THEN** o sistema abre a página de notas

#### Scenario: Navegação entre notas e categorias
- **WHEN** o usuário navega pela aplicação
- **THEN** o sistema oferece acesso às telas de notas e de categorias

#### Scenario: Uso em janela pequena
- **WHEN** o usuário acessa as telas de notas em uma janela pequena
- **THEN** a listagem, o filtro, os post-its, o checklist, os formulários e as ações permanecem utilizáveis e adaptados ao espaço disponível

#### Scenario: Respostas server-rendered
- **WHEN** o usuário acessa qualquer rota de notas
- **THEN** o sistema responde com uma página HTML renderizada no servidor, sem contrato JSON público

---

### Requirement: Proteção das operações de escrita de notas

O sistema SHALL aceitar criação, edição, exclusão e toggle de item de checklist de notas apenas por requisições POST com token antifalsificação válido.

#### Scenario: POST sem token é rejeitado
- **WHEN** uma requisição de escrita chega sem o token antifalsificação válido
- **THEN** o sistema rejeita a requisição e não altera os dados

#### Scenario: Toggle de checklist sem token é rejeitado
- **WHEN** uma requisição de toggle de checklist chega sem o token antifalsificação válido
- **THEN** o sistema rejeita a requisição e mantém o estado do item

---

## ADDED Requirements

### Requirement: Checklist da nota

O sistema SHALL permitir que uma nota tenha um checklist opcional, com até 50 itens de até 200 caracteres, ordenados, cada um marcado como concluído ou pendente, e SHALL calcular o percentual de conclusão a partir dos itens marcados.

#### Scenario: Percentual com itens mistos
- **WHEN** uma nota possui quatro itens de checklist e dois estão marcados como concluídos
- **THEN** o sistema exibe o percentual de 50% de conclusão

#### Scenario: Percentual total
- **WHEN** todos os itens de checklist de uma nota estão marcados
- **THEN** o sistema exibe 100% de conclusão

#### Scenario: Percentual zero
- **WHEN** nenhum item de checklist de uma nota está marcado
- **THEN** o sistema exibe 0% de conclusão

#### Scenario: Sem itens não exibe percentual
- **WHEN** uma nota não possui checklist
- **THEN** o sistema exibe a nota sem percentual ou barra de progresso

#### Scenario: Toggle no post-it
- **WHEN** o usuário marca ou desmarca um item de checklist diretamente no post-it
- **THEN** o sistema grava o novo estado, atualiza o percentual e renova a data de atualização da nota

#### Scenario: Toggle em nota inexistente ou excluída
- **WHEN** o toggle de checklist é solicitado para uma nota inexistente ou excluída logicamente
- **THEN** o sistema responde com não encontrado e não altera dados

#### Scenario: Item acima do limite é rejeitado
- **WHEN** um item de checklist é informado com mais de 200 caracteres
- **THEN** o sistema rejeita a operação com mensagem de validação e não grava alterações parciais

#### Scenario: Limite de itens é respeitado
- **WHEN** uma nota tenta receber mais de 50 itens de checklist
- **THEN** o sistema rejeita a operação com mensagem de validação e não grava alterações parciais

#### Scenario: Itens em branco são descartados
- **WHEN** o formulário envia uma linha de checklist com texto vazio ou apenas espaços
- **THEN** o sistema não cria item para essa linha

#### Scenario: Ordem dos itens é preservada
- **WHEN** uma nota é salva com itens de checklist em determinada ordem
- **THEN** o sistema exibe os itens na mesma ordem informada

#### Scenario: Item concluído é identificado
- **WHEN** um item de checklist está marcado como concluído
- **THEN** o sistema o exibe visualmente como concluído no post-it

#### Scenario: Checklist opcional
- **WHEN** uma nota é criada ou editada sem checklist
- **THEN** o sistema mantém a nota válida e sem itens de checklist

### Requirement: Filtro de categorias compacto com busca

O sistema SHALL apresentar o filtro de categorias em um painel compacto, permitindo buscar categorias por título sem diferenciar maiúsculas, minúsculas ou acentos, e SHALL manter as categorias selecionadas fixas e destacadas no início das opções.

#### Scenario: Seleção destaca e fixa a categoria
- **WHEN** o usuário seleciona uma categoria no filtro
- **THEN** a categoria muda de cor, exibe marca de seleção e permanece fixa antes das categorias não selecionadas

#### Scenario: Busca filtra apenas categorias não selecionadas
- **WHEN** o usuário digita um termo na busca do filtro
- **THEN** as categorias não selecionadas sem correspondência são ocultadas e as categorias selecionadas continuam visíveis

#### Scenario: Busca sem correspondência
- **WHEN** o termo digitado não corresponde a nenhuma categoria não selecionada
- **THEN** o sistema exibe um aviso de que nenhuma categoria foi encontrada, sem ocultar as categorias já selecionadas

#### Scenario: Seleção preservada ao aplicar o filtro
- **WHEN** o usuário aplica o filtro com uma ou mais categorias selecionadas
- **THEN** a URL mantém as categorias selecionadas e o painel continua exibindo-as fixas e destacadas

### Requirement: Ações com ícones

O sistema SHALL acompanhar as ações principais da interface com ícones consistentes ao lado do rótulo, mantendo contraste nos temas claro e escuro. As ações de editar, excluir e alternar tema SHALL ser somente de ícone, com nome acessível, e as ações de editar e excluir SHALL ficar ocultas até hover ou foco em telas desktop com mouse, permanecendo sempre visíveis em telas pequenas ou dispositivos sem hover.

#### Scenario: Ações exibem ícone
- **WHEN** o usuário visualiza as ações de criar, salvar, cancelar, filtrar, limpar filtro e adicionar ou remover item de checklist
- **THEN** cada ação exibe um ícone junto ao rótulo

#### Scenario: Editar, excluir e tema usam somente ícone
- **WHEN** o usuário visualiza as ações de editar, excluir ou alternar tema
- **THEN** cada ação exibe somente o ícone, com `aria-label` e `title` descrevendo a operação

#### Scenario: Ações de edição e exclusão aparecem sob demanda
- **WHEN** o usuário está em uma tela desktop com mouse e passa o mouse ou move o foco para uma nota ou categoria
- **THEN** as ações de editar e excluir ficam visíveis; fora do hover ou foco, permanecem ocultas sem deslocar o conteúdo

#### Scenario: Ações visíveis sem hover
- **WHEN** o usuário acessa a listagem em tela pequena ou dispositivo sem hover
- **THEN** as ações de editar e excluir permanecem sempre visíveis

#### Scenario: Ícone do tema acompanha a preferência
- **WHEN** o usuário alterna o tema entre Sistema, Claro e Escuro
- **THEN** o ícone do botão de tema reflete a preferência atual sem exibir múltiplos ícones
