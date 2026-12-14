# notes Specification

## Purpose

Permite registrar notas com título, descrição e prioridade, associá-las a zero ou mais categorias e consultá-las por ordem de criação e por filtro de categorias com semântica OU, preservando o histórico por exclusão lógica.

## Requirements

### Requirement: Criar nota

O sistema SHALL permitir criar uma nota com título e descrição opcionais, prioridade válida e zero ou mais categorias existentes, gravando-a como ativa e devolvendo seu identificador.

#### Scenario: Criação com dados válidos
- **WHEN** uma nota é criada com título, descrição, prioridade e categorias válidas
- **THEN** o sistema grava a nota como ativa, associa as categorias informadas e devolve o identificador gerado

#### Scenario: Criação sem categorias
- **WHEN** uma nota é criada sem nenhuma categoria
- **THEN** o sistema grava a nota ativa com zero vínculos de categoria

#### Scenario: Criação com título e descrição vazios
- **WHEN** uma nota é criada com título e descrição vazios ou apenas com espaços
- **THEN** o sistema grava a nota com esses campos vazios e mantém a prioridade informada

---

### Requirement: Editar nota

O sistema SHALL permitir editar uma nota ativa, carregando seus valores atuais e categorias, atualizando os campos e substituindo o conjunto de vínculos pelo informado.

#### Scenario: Formulário carrega os dados atuais
- **WHEN** a edição de uma nota ativa é solicitada
- **THEN** o sistema retorna título, descrição, prioridade, datas e categorias atualmente vinculadas

#### Scenario: Edição altera os campos
- **WHEN** uma nota ativa é editada com dados válidos
- **THEN** o sistema grava as alterações, renova a data de atualização e preserva a data de criação

#### Scenario: Edição substitui o conjunto de categorias
- **WHEN** uma nota é editada com um conjunto diferente de categorias
- **THEN** o conjunto salvo passa a ser exatamente o informado, removendo vínculos que não foram selecionados

#### Scenario: Edição remove todas as categorias
- **WHEN** uma nota é editada sem nenhuma categoria selecionada
- **THEN** o sistema remove todos os vínculos e mantém a nota ativa

#### Scenario: Edição de nota inexistente ou excluída
- **WHEN** a edição é solicitada para uma nota inexistente ou excluída logicamente
- **THEN** o sistema informa que a nota não foi encontrada e não altera dados

---

### Requirement: Excluir nota logicamente

O sistema SHALL excluir uma nota somente de forma lógica, marcando-a como excluída, renovando a data de atualização e preservando o registro físico no banco.

#### Scenario: Exclusão lógica
- **WHEN** a exclusão de uma nota ativa é confirmada
- **THEN** o sistema marca a nota como excluída, renova a data de atualização e informa sucesso

#### Scenario: Nota excluída some da listagem e do filtro
- **WHEN** a lista de notas é consultada após uma exclusão lógica
- **THEN** a nota excluída não aparece em nenhuma listagem nem em resultados de filtro

#### Scenario: Nota excluída não pode ser editada
- **WHEN** a edição de uma nota excluída logicamente é solicitada
- **THEN** o sistema informa que a nota não foi encontrada

#### Scenario: Exclusão de nota inexistente
- **WHEN** a exclusão é solicitada para uma nota que não existe
- **THEN** o sistema informa que a nota não foi encontrada e não altera dados

---

### Requirement: Consultar nota por identificador

O sistema SHALL retornar uma nota ativa com suas categorias ao consultá-la por identificador.

#### Scenario: Nota ativa é retornada
- **WHEN** uma nota ativa é consultada pelo seu identificador
- **THEN** o sistema retorna os dados da nota e as categorias vinculadas

#### Scenario: Nota inexistente ou excluída não é retornada
- **WHEN** uma nota inexistente ou excluída logicamente é consultada pelo identificador
- **THEN** o sistema não retorna a nota

---

### Requirement: Listar notas

O sistema SHALL listar somente notas ativas, em ordem decrescente de criação, incluindo prioridade, categorias e data de criação.

#### Scenario: Lista apenas notas ativas
- **WHEN** a lista de notas é consultada
- **THEN** o sistema retorna apenas notas não excluídas

#### Scenario: Ordem por criação decrescente
- **WHEN** existem notas com datas de criação diferentes
- **THEN** o sistema retorna primeiro as notas mais recentes

#### Scenario: Lista inclui dados de exibição
- **WHEN** a lista de notas é consultada
- **THEN** cada nota inclui sua prioridade, suas categorias e sua data de criação

---

### Requirement: Filtrar notas por categorias

O sistema SHALL filtrar a lista por uma ou mais categorias com semântica OU, retornando as notas ativas que tenham ao menos uma categoria selecionada; sem seleção, retorna todas as notas ativas.

#### Scenario: Filtro sem categorias selecionadas
- **WHEN** a lista é consultada sem nenhuma categoria selecionada
- **THEN** o sistema retorna todas as notas ativas

#### Scenario: Filtro com uma categoria
- **WHEN** a lista é filtrada por uma categoria
- **THEN** o sistema retorna apenas notas ativas vinculadas àquela categoria

#### Scenario: Filtro com várias categorias usa semântica OU
- **WHEN** a lista é filtrada por duas ou mais categorias
- **THEN** o sistema retorna notas ativas vinculadas a pelo menos uma das categorias selecionadas

#### Scenario: Nota sem categoria não aparece em filtro com seleção
- **WHEN** a lista é filtrada por qualquer categoria
- **THEN** notas ativas sem nenhuma categoria não são retornadas

---

### Requirement: Gerenciar vínculos entre nota e categorias

O sistema SHALL permitir que uma nota tenha zero, uma ou várias categorias e SHALL impedir a gravação de vínculos duplicados.

#### Scenario: Nota sem categoria
- **WHEN** uma nota é gravada sem categorias
- **THEN** o sistema mantém a nota com zero vínculos

#### Scenario: Nota com várias categorias
- **WHEN** uma nota é gravada com várias categorias existentes
- **THEN** o sistema cria um vínculo para cada categoria distinta informada

#### Scenario: Identificadores duplicados não duplicam vínculos
- **WHEN** a mesma categoria é informada mais de uma vez para uma nota
- **THEN** o sistema grava apenas um vínculo para aquela categoria

---

### Requirement: Prioridade da nota

O sistema SHALL aceitar apenas as prioridades Baixa, Media e Alta, assumindo Media quando a prioridade não for informada.

#### Scenario: Prioridades válidas são persistidas
- **WHEN** uma nota é criada ou editada com uma prioridade válida
- **THEN** o sistema grava exatamente a prioridade informada

#### Scenario: Prioridade omitida assume Média
- **WHEN** uma nota é criada sem prioridade informada
- **THEN** o sistema grava a nota com prioridade Media

#### Scenario: Prioridade inválida é rejeitada
- **WHEN** uma nota é criada ou editada com um valor de prioridade fora dos três níveis permitidos
- **THEN** o sistema rejeita a operação com mensagem de validação e não grava a nota

---

### Requirement: Validação dos campos da nota

O sistema SHALL limitar o título a 120 caracteres e a descrição a 4.000 caracteres, aparando espaços nas extremidades antes de gravar.

#### Scenario: Título acima do limite é rejeitado
- **WHEN** uma nota é criada ou editada com título acima de 120 caracteres
- **THEN** o sistema rejeita a operação com mensagem de validação

#### Scenario: Descrição acima do limite é rejeitada
- **WHEN** uma nota é criada ou editada com descrição acima de 4.000 caracteres
- **THEN** o sistema rejeita a operação com mensagem de validação

#### Scenario: Espaços nas extremidades são removidos
- **WHEN** uma nota é gravada com espaços no início ou no fim do título ou da descrição
- **THEN** o sistema grava esses textos sem os espaços das extremidades

#### Scenario: Falha de validação não persiste dados
- **WHEN** a criação ou edição de uma nota falha na validação
- **THEN** o sistema não grava nem altera a nota

---

### Requirement: Auditoria de datas da nota

O sistema SHALL registrar criação e atualização em UTC, definindo ambas na criação e renovando apenas a atualização em edições e exclusões lógicas.

#### Scenario: Criação define as duas datas
- **WHEN** uma nota é criada
- **THEN** o sistema registra a mesma data UTC em criação e atualização

#### Scenario: Edição renova apenas a atualização
- **WHEN** uma nota é editada
- **THEN** o sistema renova a data de atualização e preserva a data de criação

#### Scenario: Exclusão lógica renova a atualização
- **WHEN** uma nota é excluída logicamente
- **THEN** o sistema renova a data de atualização e preserva a data de criação

#### Scenario: Datas são retornadas em UTC
- **WHEN** os dados de uma nota são retornados pelo sistema
- **THEN** as datas de criação e atualização estão em UTC

---

### Requirement: Rejeitar categorias inexistentes

O sistema SHALL rejeitar a criação ou edição de uma nota quando qualquer categoria informada não existir, sem gravar alterações parciais.

#### Scenario: Categoria inexistente na criação
- **WHEN** uma nota é criada informando uma categoria que não existe
- **THEN** o sistema rejeita a criação com mensagem amigável e não grava a nota

#### Scenario: Categoria inexistente na edição
- **WHEN** uma nota é editada informando uma categoria que não existe
- **THEN** o sistema rejeita a edição com mensagem amigável e mantém os dados anteriores

#### Scenario: Erro não expõe detalhes técnicos
- **WHEN** uma categoria inexistente é informada
- **THEN** a mensagem exibida é compreensível para o usuário e não contém detalhes internos do banco

---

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
