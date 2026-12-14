# Spec Delta

## Purpose

Define como a interface escolhe e aplica tema claro ou escuro, seguindo o sistema por padrão e permitindo uma preferência manual persistente.

## ADDED Requirements

### Requirement: Tema automático pelo sistema

O sistema SHALL aplicar tema claro quando a preferência do sistema for clara e tema escuro quando for escura, sem exigir ação do usuário.

#### Scenario: Sistema em modo claro
- **WHEN** o usuário acessa a aplicação com a preferência do sistema em modo claro
- **THEN** a interface é exibida em tema claro

#### Scenario: Sistema em modo escuro
- **WHEN** o usuário acessa a aplicação com a preferência do sistema em modo escuro
- **THEN** a interface é exibida em tema escuro

#### Scenario: Mudança de preferência com a aplicação aberta
- **WHEN** a preferência do sistema muda enquanto a aplicação está aberta no modo automático
- **THEN** a interface acompanha a nova preferência sem recarregar a página

#### Scenario: Sistema sem preferência identificável
- **WHEN** a preferência do sistema não puder ser identificada
- **THEN** a interface usa o tema claro como padrão

---

### Requirement: Alternância manual de tema

O sistema SHALL oferecer um controle acessível para alternar entre os estados Sistema, Claro e Escuro, exibindo o estado atual e mantendo a escolha após recarregar ou navegar entre páginas.

#### Scenario: Usuário escolhe tema claro
- **WHEN** o usuário seleciona o tema claro
- **THEN** a interface passa a usar o tema claro e a escolha é mantida nas próximas páginas

#### Scenario: Usuário escolhe tema escuro
- **WHEN** o usuário seleciona o tema escuro
- **THEN** a interface passa a usar o tema escuro e a escolha é mantida nas próximas páginas

#### Scenario: Usuário volta ao modo sistema
- **WHEN** o usuário seleciona o estado Sistema
- **THEN** a interface volta a seguir a preferência do sistema

#### Scenario: Controle acessível
- **WHEN** o usuário navega pelo controle de tema com teclado ou leitor de tela
- **THEN** o sistema informa o estado atual do tema e permite alternar entre os três estados

---

### Requirement: Legibilidade nos dois temas

O sistema SHALL manter contraste e legibilidade de textos, controles, post-its, alertas, tabelas e mensagens nos temas claro e escuro.

#### Scenario: Notas e categorias no tema escuro
- **WHEN** o usuário acessa as telas de notas ou categorias com o tema escuro
- **THEN** textos, tabelas, formulários e ações permanecem legíveis e com contraste adequado

#### Scenario: Post-its coloridos nos dois temas
- **WHEN** o usuário visualiza post-its com qualquer prioridade nos temas claro ou escuro
- **THEN** o texto e os controles do post-it mantêm contraste e legibilidade

#### Scenario: Componentes sem cores fixas incompatíveis
- **WHEN** o tema é alterado
- **THEN** navegação, alertas, botões, campos e estados vazios acompanham o tema sem manter cores fixas incompatíveis
