# categories Specification

## Purpose

Permite ao usuário organizar as notas em categorias reutilizáveis, gerenciando seu ciclo de vida (listar, criar, renomear e excluir) com títulos únicos e sem afetar as notas ao remover uma categoria.

## Requirements

### Requirement: Listar categorias

O sistema SHALL exibir todas as categorias cadastradas, com título, data de criação e data de atualização, em ordem alfabética de título.

#### Scenario: Categorias cadastradas são exibidas
- **WHEN** o usuário acessa a página de categorias
- **THEN** o sistema lista todas as categorias com título, criação e atualização, em ordem alfabética

#### Scenario: Lista vazia exibe estado vazio
- **WHEN** o usuário acessa a página de categorias e não há categorias cadastradas
- **THEN** o sistema exibe uma mensagem de estado vazio com um comando para criar a primeira categoria

---

### Requirement: Criar categoria

O sistema SHALL permitir criar uma categoria informando um título, e SHALL exibir a nova categoria na listagem após a gravação, com mensagem de sucesso.

#### Scenario: Criação com título válido
- **WHEN** o usuário informa um título válido e envia o formulário de criação
- **THEN** o sistema grava a categoria, exibe mensagem de sucesso e a inclui na listagem

#### Scenario: Título é aparado antes de salvar
- **WHEN** o usuário informa um título com espaços no início ou no fim
- **THEN** o sistema grava o título sem esses espaços

#### Scenario: Título obrigatório
- **WHEN** o usuário envia o formulário com título vazio ou apenas com espaços
- **THEN** o sistema rejeita a criação, exibe a mensagem "O título da categoria é obrigatório." e preserva os dados digitados

#### Scenario: Limite de tamanho do título
- **WHEN** o usuário informa um título com mais de 60 caracteres
- **THEN** o sistema rejeita a criação e exibe a mensagem "O título da categoria deve ter no máximo 60 caracteres."

---

### Requirement: Editar categoria

O sistema SHALL permitir renomear uma categoria existente, carregando o título atual no formulário e preservando as notas vinculadas.

#### Scenario: Formulário carrega os dados atuais
- **WHEN** o usuário solicita a edição de uma categoria existente
- **THEN** o sistema exibe o formulário preenchido com o título atual da categoria

#### Scenario: Renomeação válida
- **WHEN** o usuário altera o título para um valor válido e envia o formulário
- **THEN** o sistema grava o novo título, exibe mensagem de sucesso e atualiza a listagem

#### Scenario: Edição de categoria inexistente
- **WHEN** o usuário solicita a edição de uma categoria que não existe
- **THEN** o sistema responde com não encontrado

---

### Requirement: Excluir categoria

O sistema SHALL excluir uma categoria somente após confirmação explícita, removendo seus vínculos com notas e preservando todas as notas.

#### Scenario: Confirmação antes de excluir
- **WHEN** o usuário solicita a exclusão de uma categoria
- **THEN** o sistema exibe uma confirmação com o título da categoria e o aviso de que a ação não pode ser desfeita

#### Scenario: Exclusão confirmada
- **WHEN** o usuário confirma a exclusão
- **THEN** o sistema remove a categoria, exibe mensagem de sucesso e ela deixa de aparecer na listagem

#### Scenario: Cancelamento da exclusão
- **WHEN** o usuário cancela a confirmação
- **THEN** o sistema mantém a categoria e retorna à listagem sem alterações

#### Scenario: Notas são preservadas
- **WHEN** uma categoria vinculada a notas é excluída
- **THEN** os vínculos com essa categoria são removidos e as notas continuam existindo

#### Scenario: Exclusão de categoria inexistente
- **WHEN** o usuário confirma a exclusão de uma categoria que não existe
- **THEN** o sistema responde com não encontrado

---

### Requirement: Unicidade de título sem diferenciar maiúsculas

O sistema SHALL impedir duas categorias com o mesmo título, comparando sem diferenciar maiúsculas de minúsculas e desconsiderando espaços nas extremidades.

#### Scenario: Título duplicado é rejeitado
- **WHEN** já existe a categoria "Trabalho" e o usuário tenta criar "trabalho" ou " TRABALHO "
- **THEN** o sistema rejeita a operação e exibe a mensagem "Já existe uma categoria com esse título."

#### Scenario: Renomear para um título existente é rejeitado
- **WHEN** o usuário tenta renomear uma categoria para um título já usado por outra categoria, ignorando caixa e espaços nas extremidades
- **THEN** o sistema rejeita a operação com a mesma mensagem de duplicidade e preserva os dados digitados

#### Scenario: Manter o próprio título na edição
- **WHEN** o usuário edita uma categoria sem alterar o título
- **THEN** o sistema aceita a gravação, pois a comparação de unicidade ignora a própria categoria

#### Scenario: Duplicidade concorrente vira erro amigável
- **WHEN** duas gravações simultâneas disputam o mesmo título
- **THEN** o sistema converte a violação de unicidade do banco em erro de validação amigável, sem expor detalhes técnicos

---

### Requirement: Auditoria de datas

O sistema SHALL registrar as datas de criação e de atualização em UTC e SHALL exibi-las convertidas para o horário local do navegador/servidor.

#### Scenario: Criação define as datas
- **WHEN** uma categoria é criada
- **THEN** o sistema registra a mesma data UTC em criação e atualização

#### Scenario: Edição renova apenas a atualização
- **WHEN** uma categoria é renomeada
- **THEN** o sistema renova a data de atualização e preserva a data de criação

#### Scenario: Exibição em hora local
- **WHEN** o sistema exibe as datas de uma categoria
- **THEN** as datas aparecem em hora local no formato `dd/MM/yyyy HH:mm`

---

### Requirement: Feedback e interface em português

O sistema SHALL fornecer mensagens de feedback em português do Brasil e SHALL manter as telas de categorias navegáveis em janelas pequenas.

#### Scenario: Mensagens de sucesso
- **WHEN** uma categoria é criada, renomeada ou excluída com sucesso
- **THEN** o sistema exibe uma mensagem de sucesso correspondente na listagem

#### Scenario: Erros preservam os dados digitados
- **WHEN** uma operação de criação ou edição falha na validação
- **THEN** o sistema devolve o formulário com as mensagens de erro e os valores já digitados

#### Scenario: Navegação responsiva
- **WHEN** o usuário acessa as telas de categorias em uma janela pequena
- **THEN** a navegação e os formulários permanecem utilizáveis, com a lista adaptada ao espaço disponível

---

### Requirement: Proteção das operações de escrita

O sistema SHALL aceitar criação, edição e exclusão de categorias apenas por requisições POST com token antifalsificação válido.

#### Scenario: POST sem token é rejeitado
- **WHEN** uma requisição de escrita chega sem o token antifalsificação válido
- **THEN** o sistema rejeita a requisição e não altera os dados
