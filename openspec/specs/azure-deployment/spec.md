# azure-deployment Specification

## Purpose

Garante a cadeia CI → CD em que a integração contínua constrói e publica o artefato e a publicação em produção somente ocorre após o sucesso do CI, configurando o Web App e atualizando o Azure SQL antes de enviar o novo pacote, falhando sem publicar quando qualquer etapa não conclui.

## Requirements

### Requirement: CD somente após o CI concluir com sucesso

O CD SHALL iniciar a publicação somente quando a execução do CI que o disparou concluir com sucesso em um `push` na branch principal ou em disparo manual dela, usando o artefato e o commit exatamente dessa execução do CI.

#### Scenario: CI bem-sucedido na main encadeia o CD

- **WHEN** uma execução do CI de um push na branch principal conclui com sucesso
- **THEN** o CD baixa o artefato `.net-app` dessa execução do CI, usa o commit dela nas migrations e prossegue para App Settings, migrations e deploy

#### Scenario: Falha ou cancelamento do CI não publica

- **WHEN** uma execução do CI falha ou é cancelada
- **THEN** nenhum job do CD executa migração ou deploy e a versão em execução permanece a anterior

#### Scenario: CI de pull request não publica

- **WHEN** uma execução do CI bem-sucedida foi disparada por pull request
- **THEN** o CD não publica em produção, mesmo com o CI verde

---

### Requirement: Configuração de produção antes do deploy

O pipeline SHALL configurar, antes de publicar o pacote, a connection string de produção e o ambiente `Production` no Web App, a partir do secret de conexão já existente no repositório remoto, de forma idempotente a cada execução.

#### Scenario: App Settings definidos antes do pacote

- **WHEN** o pipeline de produção é executado com o secret de conexão presente
- **THEN** o Web App recebe `ConnectionStrings__DefaultConnection` com o valor do secret e `ASPNETCORE_ENVIRONMENT` igual a `Production` antes que o novo pacote seja enviado

#### Scenario: Execução repetida não duplica configurações

- **WHEN** o pipeline é executado novamente com os mesmos valores
- **THEN** os App Settings permanecem com os mesmos nomes e valores, sem entradas duplicadas

#### Scenario: Secret ausente ou vazio interrompe a publicação

- **WHEN** o secret de conexão está ausente ou vazio
- **THEN** o pipeline falha antes de configurar o Web App e antes de publicar o pacote

---

### Requirement: Migrations de produção antes do deploy

O pipeline SHALL aplicar, antes de publicar o pacote, todas as migrations pendentes do código publicado no banco de produção configurado, executando somente migrations de subida na ordem versionada.

#### Scenario: Banco de produção vazio recebe o schema completo

- **WHEN** o pipeline é executado e o banco de produção ainda não possui o schema da aplicação
- **THEN** as migrations pendentes criam as tabelas, índices e vínculos da versão publicada antes que o novo pacote entre em execução

#### Scenario: Banco já atualizado não sofre alteração

- **WHEN** o pipeline é executado e o banco já está na versão mais recente do schema
- **THEN** nenhuma migration pendente é aplicada e o pipeline prossegue para o deploy

#### Scenario: Falha de conexão com o banco interrompe a publicação

- **WHEN** o runner não consegue se conectar ao banco de produção durante a migração
- **THEN** o pipeline falha e o novo pacote não é publicado

---

### Requirement: Falha na preparação não publica a nova versão

O pipeline SHALL interromper a publicação quando a validação do secret, a configuração dos App Settings ou a migração falhar, mantendo a versão em execução e sem aplicar rollback automático de schema.

#### Scenario: Falha ao configurar os App Settings

- **WHEN** a escrita dos App Settings no Web App falha
- **THEN** o pipeline é encerrado com erro, a migração e o deploy não executam e a versão atual continua em execução

#### Scenario: Falha ao aplicar migrations

- **WHEN** uma migration falha no banco de produção
- **THEN** o pipeline é encerrado com erro antes do deploy e nenhuma migration de descida é executada automaticamente

#### Scenario: Falha do deploy após a migração

- **WHEN** as migrations são aplicadas, mas o envio do pacote falha
- **THEN** o schema pode estar à frente do código em execução, sem reversão automática, e a correção é uma nova execução do pipeline

---

### Requirement: Segredo de conexão fora do repositório

A connection string de produção SHALL existir apenas no secret do repositório remoto e no App Setting do Web App, nunca em arquivos versionados, e SHALL NOT ser impressa nos logs do pipeline.

#### Scenario: Repositório permanece sem o valor de produção

- **WHEN** o workflow e os arquivos da aplicação são inspecionados no repositório
- **THEN** nenhum deles contém a connection string de produção, apenas a referência ao secret

#### Scenario: Logs da execução não expõem o segredo

- **WHEN** uma execução do pipeline configura os App Settings e aplica as migrations
- **THEN** os logs mostram os passos executados sem exibir o valor da connection string

---

### Requirement: Workflows CI e CD em arquivos próprios

O sistema SHALL manter a integração contínua em `.github/workflows/ci.yml` e a publicação em produção em `.github/workflows/cd.yml`, substituindo o arquivo único gerado pela Azure com nome derivado do Web App, sem alterar os passos do job `build` nem do job `deploy` existentes.

#### Scenario: Apenas ci.yml e cd.yml existem como workflows

- **WHEN** o conteúdo do repositório é inspecionado após a mudança
- **THEN** existem `.github/workflows/ci.yml` e `.github/workflows/cd.yml`, o antigo `main_app-notekeeper-backend.yml` não existe mais e, fora os textos desta change que descrevem a separação, nenhum arquivo de workflow, código ou documentação referencia o nome antigo

#### Scenario: Push na main executa o CI e depois o CD

- **WHEN** há um push em `main`
- **THEN** o CI constrói e publica o artefato `.net-app` e, somente após o sucesso dele, o CD baixa esse artefato e executa o deploy

#### Scenario: Disparo manual do CI encadeia o CD

- **WHEN** o CI é disparado manualmente a partir da branch principal e conclui com sucesso
- **THEN** o CD é executado em seguida com o artefato e o commit dessa execução do CI

---

### Requirement: Produção sem seed e sem migração no startup

A aplicação SHALL manter a aplicação automática de migrations e o seed restritos ao ambiente Development, de modo que o ambiente Production não crie dados de exemplo nem dependa de migração executada na inicialização.

#### Scenario: Primeira execução em produção com banco vazio

- **WHEN** a aplicação sobe em Production pela primeira vez, após o pipeline aplicar as migrations
- **THEN** as tabelas existem, nenhuma categoria ou nota de exemplo é criada e a listagem abre vazia

#### Scenario: Development local continua inicializando o banco

- **WHEN** a aplicação é executada localmente em Development com um banco vazio
- **THEN** as migrations pendentes e o seed continuam sendo aplicados na inicialização, como hoje
