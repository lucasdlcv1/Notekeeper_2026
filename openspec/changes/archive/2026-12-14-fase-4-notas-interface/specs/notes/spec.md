# Spec Delta

## ADDED Requirements

### Requirement: Página de notas

O sistema SHALL exibir uma página server-rendered com as notas ativas em cards, mostrando título (ou "(Sem título)" quando vazio), prioridade, categorias e data de criação em hora local, na ordem de criação decrescente.

#### Scenario: Lista exibe notas ativas

- **WHEN** o usuário acessa a página de notas
- **THEN** o sistema lista apenas notas não excluídas, com título, prioridade, categorias e data de criação em hora local

#### Scenario: Ordem por criação decrescente

- **WHEN** existem notas com datas de criação diferentes
- **THEN** o sistema exibe primeiro as notas mais recentes

#### Scenario: Título vazio usa fallback

- **WHEN** uma nota sem título é exibida na listagem ou na confirmação de exclusão
- **THEN** o sistema mostra "(Sem título)" no lugar do título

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

O sistema SHALL oferecer um formulário server-rendered para criar e editar notas com título, descrição, prioridade e zero ou mais categorias, carregando os valores atuais na edição e preservando os dados digitados quando houver erro de validação.

#### Scenario: Criação carrega valores padrão

- **WHEN** o usuário abre o formulário de criação
- **THEN** o sistema exibe os campos vazios, a prioridade padrão "Média" e as categorias disponíveis para seleção

#### Scenario: Edição carrega os dados atuais

- **WHEN** o usuário abre a edição de uma nota ativa
- **THEN** o sistema preenche título, descrição, prioridade e as categorias atualmente vinculadas

#### Scenario: Criação válida

- **WHEN** o usuário envia o formulário de criação com dados válidos
- **THEN** o sistema grava a nota, exibe uma mensagem de sucesso e volta para a listagem

#### Scenario: Edição válida

- **WHEN** o usuário envia o formulário de edição com dados válidos
- **THEN** o sistema grava as alterações, exibe uma mensagem de sucesso e volta para a listagem

#### Scenario: Erro preserva os dados digitados

- **WHEN** uma criação ou edição falha na validação
- **THEN** o sistema devolve o formulário com as mensagens de erro e os valores já digitados

#### Scenario: Limites dos campos são validados

- **WHEN** o usuário informa título acima de 120 caracteres ou descrição acima de 4.000 caracteres
- **THEN** o sistema rejeita a operação e exibe a mensagem de validação correspondente no formulário

#### Scenario: Categorias opcionais

- **WHEN** o usuário envia o formulário sem marcar nenhuma categoria
- **THEN** o sistema grava a nota com zero vínculos e mantém a nota ativa

---

### Requirement: Filtro de categorias na página de notas

O sistema SHALL permitir filtrar a página de notas por uma ou mais categorias usando checkboxes e envio GET, aplicando semântica OU, e SHALL oferecer um comando para limpar a seleção e voltar a todas as notas ativas.

#### Scenario: Filtro por uma categoria

- **WHEN** o usuário marca uma categoria e envia o filtro
- **THEN** o sistema exibe apenas notas ativas vinculadas àquela categoria

#### Scenario: Filtro por várias categorias usa semântica OU

- **WHEN** o usuário marca duas ou mais categorias e envia o filtro
- **THEN** o sistema exibe notas ativas vinculadas a pelo menos uma das categorias selecionadas

#### Scenario: Nenhuma categoria selecionada

- **WHEN** o usuário envia o filtro sem marcar categorias
- **THEN** o sistema exibe todas as notas ativas

#### Scenario: Limpar filtro

- **WHEN** o usuário aciona o comando de limpar filtro
- **THEN** o sistema remove a seleção, restaura a lista completa e desmarca os checkboxes

#### Scenario: Seleção refletida na interface

- **WHEN** a página é carregada com um filtro aplicado
- **THEN** o sistema mantém as categorias selecionadas marcadas nos checkboxes

---

### Requirement: Confirmação de exclusão de nota

O sistema SHALL solicitar confirmação explícita antes de excluir uma nota, exibindo seu título (ou "(Sem título)") e um aviso de que a ação não pode ser desfeita, e SHALL executar a exclusão somente por POST.

#### Scenario: Confirmação antes de excluir

- **WHEN** o usuário solicita a exclusão de uma nota ativa
- **THEN** o sistema exibe uma página de confirmação com a identificação da nota e o aviso de que a ação não pode ser desfeita

#### Scenario: Exclusão confirmada

- **WHEN** o usuário confirma a exclusão
- **THEN** o sistema exclui logicamente a nota, exibe uma mensagem de sucesso e volta para a listagem

#### Scenario: Cancelamento da exclusão

- **WHEN** o usuário cancela a confirmação
- **THEN** o sistema mantém a nota e retorna à listagem sem alterações

#### Scenario: Nota inexistente ou excluída

- **WHEN** a confirmação ou a exclusão é solicitada para uma nota inexistente ou já excluída
- **THEN** o sistema responde com não encontrado e não altera dados

---

### Requirement: Feedback das operações de notas

O sistema SHALL exibir mensagens de feedback em português do Brasil após criar, editar e excluir notas, e SHALL apresentar erros de validação no formulário sem expor detalhes técnicos.

#### Scenario: Mensagens de sucesso

- **WHEN** uma nota é criada, editada ou excluída com sucesso
- **THEN** o sistema exibe a mensagem de sucesso correspondente na listagem

#### Scenario: Erros de validação no formulário

- **WHEN** uma operação de criação ou edição falha na validação
- **THEN** o sistema exibe as mensagens no formulário e preserva os dados digitados

#### Scenario: Erro de categoria inexistente

- **WHEN** o formulário informa uma categoria que não existe
- **THEN** o sistema exibe uma mensagem amigável no resumo de validação e não grava a nota

---

### Requirement: Navegação e responsividade das telas de notas

O sistema SHALL incluir o acesso às telas de notas na navegação principal e SHALL manter listagem, filtro e formulários utilizáveis em janelas pequenas, entregando apenas páginas HTML server-rendered, sem endpoints JSON de API.

#### Scenario: Link de navegação para notas

- **WHEN** o usuário navega pela aplicação
- **THEN** o sistema oferece um link "Notas" que leva à página de notas

#### Scenario: Uso em janela pequena

- **WHEN** o usuário acessa as telas de notas em uma janela pequena
- **THEN** a listagem, o filtro, os formulários e as ações permanecem utilizáveis e adaptados ao espaço disponível

#### Scenario: Respostas server-rendered

- **WHEN** o usuário acessa qualquer rota de notas
- **THEN** o sistema responde com uma página HTML renderizada no servidor, sem contrato JSON público

---

### Requirement: Proteção das operações de escrita de notas

O sistema SHALL aceitar criação, edição e exclusão de notas apenas por requisições POST com token antifalsificação válido.

#### Scenario: POST sem token é rejeitado

- **WHEN** uma requisição de escrita chega sem o token antifalsificação válido
- **THEN** o sistema rejeita a requisição e não altera os dados
