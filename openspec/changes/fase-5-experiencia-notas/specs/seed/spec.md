# Spec Delta

## Purpose

Define os dados de exemplo e a inicialização do banco em Development para demonstrar o NoteKeeper em uma instalação vazia.

## ADDED Requirements

### Requirement: Seed idempotente de dados de exemplo

O sistema SHALL popular um banco vazio, apenas em Development, com categorias e notas simples de exemplo, sem checklists, e SHALL não duplicar nem alterar dados em execuções seguintes.

#### Scenario: Banco vazio recebe os dados de exemplo
- **WHEN** a aplicação inicia em Development com o banco vazio
- **THEN** o sistema cria as categorias e notas de exemplo

#### Scenario: Reinício não duplica dados
- **WHEN** a aplicação reinicia após o seed já ter sido executado
- **THEN** o sistema mantém a quantidade de categorias e notas existente, sem criar duplicatas

#### Scenario: Banco já populado não é alterado
- **WHEN** a aplicação inicia em Development com notas ou categorias já cadastradas
- **THEN** o seed não cria nem altera dados de exemplo

#### Scenario: Seed fora de Development
- **WHEN** a aplicação inicia em um ambiente diferente de Development
- **THEN** o seed não é executado

---

### Requirement: Conteúdo dos dados de exemplo

O seed SHALL criar as categorias Trabalho, Pessoal e Estudos e cerca de seis notas com descrições, cobrindo as três prioridades, notas sem categoria e notas com múltiplas categorias, todas sem checklist.

#### Scenario: Categorias de exemplo são criadas
- **WHEN** o seed é executado
- **THEN** as categorias Trabalho, Pessoal e Estudos existem uma única vez

#### Scenario: Notas cobrem os cenários de demonstração
- **WHEN** o seed é executado
- **THEN** existem notas com prioridade Baixa, Media e Alta, incluindo notas sem categoria e notas com mais de uma categoria

#### Scenario: Notas de exemplo são simples
- **WHEN** o seed é executado
- **THEN** nenhuma nota de exemplo possui itens de checklist

---

### Requirement: Inicialização do banco em Development

O sistema SHALL aplicar migrations pendentes na inicialização em Development antes de executar o seed, e SHALL manter a aplicação explícita de migrations em produção.

#### Scenario: Migrations pendentes em Development
- **WHEN** a aplicação inicia em Development com migrations pendentes
- **THEN** o sistema aplica as migrations antes de disponibilizar a aplicação e em seguida executa o seed quando aplicável

#### Scenario: Produção não aplica migrations automaticamente
- **WHEN** a aplicação inicia em produção
- **THEN** o sistema não aplica migrations nem executa o seed automaticamente

#### Scenario: Falha de conexão na inicialização
- **WHEN** o banco não está disponível durante a inicialização em Development
- **THEN** a aplicação não inicia silenciosamente e o erro fica visível para diagnóstico
