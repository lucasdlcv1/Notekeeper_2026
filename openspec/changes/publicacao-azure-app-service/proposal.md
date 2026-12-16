# Proposal

## Why

O workflow criado pela Azure, em um único arquivo com os jobs `build` e `deploy`, apenas compila, publica e envia o artefato para o Web App `app-notekeeper-backend`. Na publicação atual, porém, a aplicação subiria em **Production** sem duas preparações essenciais: o `appsettings.json` publicado traz a connection string padrão de LocalDB, e as migrations só são aplicadas automaticamente em **Development** (`DatabaseInitializer` + seed), nunca em produção.

Com os recursos já criados no grupo `rg-notekeeper-backend` — Web App e plano na região Canada Central, SQL Server `notekeeper-sql-prod` e banco `free-sql-db-5449137` na Central US — é preciso separar esse arquivo em CI e CD — com o CD dependendo do sucesso do CI — e editar o job de deploy para que a configuração e o schema de produção estejam prontos **antes** de a nova versão ser publicada, em vez de depender de configuração manual no portal ou de a aplicação falhar na primeira requisição.

## What Changes

- Criar `.github/workflows/ci.yml` (nome de exibição `CI`) extraindo o job `build` atual — checkout, setup do .NET, build, publish e upload do artefato `.net-app` — com gatilhos em `push` para `main`, `pull_request` para `main` e `workflow_dispatch`; o CI não recebe login no Azure, segredos de produção nem publica nada.
- Renomear o arquivo atual de `.github/workflows/main_app-notekeeper-backend.yml` para `.github/workflows/cd.yml` (com `git mv`, preservando o histórico), remover dele o job `build` e editar somente o job `deploy`, preservando o artefato `.net-app` e o login OIDC já existentes.
- Fazer o CD depender do CI: `cd.yml` (nome de exibição `CD`) dispara por `workflow_run` ao término do workflow `CI` na branch `main`, mas o job de deploy só executa quando essa execução do CI concluiu com sucesso (em `push` na `main` ou em disparo manual do CI) — falha, cancelamento ou CI de pull request não publicam nada; o CD baixa o artefato exatamente da execução do CI que o disparou e usa o commit dela nas migrations.
- Antes do passo `Deploy to Azure Web App`, validar que o secret `AZURESQL_CONNECTIONSTRING` existe e não está vazio, sem imprimir o valor nos logs.
- Antes do deploy, configurar os App Settings do Web App `app-notekeeper-backend` (grupo `rg-notekeeper-backend`) a partir do secret:
  - `ConnectionStrings__DefaultConnection` = valor de `AZURESQL_CONNECTIONSTRING` (a variável de ambiente sobrescreve o LocalDB do `appsettings.json` publicado);
  - `ASPNETCORE_ENVIRONMENT` = `Production` (explícito; garante que o inicializador/seed de Development não rode em produção).
- Antes do deploy, e **depois** da configuração dos App Settings, aplicar as migrations pendentes no banco de produção com o `dotnet-ef` na mesma versão 10.0.16 dos pacotes EF Core do projeto, usando o projeto `NoteKeeper.Infrastructure` como projeto de migrations e o `NoteKeeper.Web` como startup project — nunca um `Down`/rollback automático.
- Tornar a cadeia *fail-fast*: se o CI falhar ou for cancelado, o CD não publica; se a configuração dos App Settings ou a migração falhar no CD, o passo de deploy não executa, a versão em execução não é substituída e nenhum `Down` é aplicado automaticamente.
- Manter o comportamento atual da aplicação fora do pipeline: sem migration automática no startup em Production, sem seed fora de Development e sem novas migrations, entidades ou dependências de aplicação.
- Validar a primeira publicação de ponta a ponta: push em `main` executa o CI, o sucesso dispara automaticamente o CD, as migrations são aplicadas no banco `free-sql-db-5449137`, a aplicação responde em `/Notes` a partir do Azure SQL e nenhum dado de exemplo do seed existe em produção.
- Atualizar README e TDD com o novo fluxo de publicação, os nomes dos recursos/secret e a ordem das etapas.
- Fora de escopo: recriar a infraestrutura (Bicep/Terraform), slot de staging/swap, domínio personalizado e certificado, autenticação da aplicação, Azure Key Vault, autenticação do banco via identidade gerenciada e automação de regras de firewall do SQL Server.

## Capabilities

### New Capabilities

- `azure-deployment`: integração contínua que constrói e publica o artefato, seguida de publicação em produção no Azure App Service somente após o sucesso do CI, com configuração prévia dos App Settings, aplicação prévia das migrations EF Core no Azure SQL e falha sem deploy quando qualquer etapa não conclui.

### Modified Capabilities

- Nenhuma: nenhuma spec existente muda de comportamento; notas, categorias, agenda, notificações, seed e tema continuam como estão.

## Impact

- **Workflows:** o arquivo atual é dividido em dois — novo `.github/workflows/ci.yml` com o job `build` extraído (gatilhos `push`/`pull_request` para `main` e `workflow_dispatch`, sem segredos do Azure) e `.github/workflows/cd.yml` renomeado a partir do arquivo atual apenas com o job `deploy` editado (gatilho `workflow_run` do `CI` concluído na branch `main`, com guarda de sucesso, download do artefato da execução do CI e checkout no `head_sha` dela; novos passos de validação do secret, App Settings via `az webapp config appsettings set` após o `azure/login` existente e migração via `dotnet ef database update`, todos antes de `azure/webapps-deploy`). Fora os textos desta change que descrevem a própria renomeação/separação, nenhum outro arquivo do repositório referencia o nome antigo. O apply pode ajustar o comando de `publish` no CI somente se a validação do artefato mostrar que ele não contém a saída do `NoteKeeper.Web`.
- **Código da aplicação:** nenhuma alteração prevista em `Program.cs`, `DbContext`, mapeamentos, migrations ou `appsettings.json`; o gate `IsDevelopment()` continua sendo o único responsável por migrations/seed automáticos locais.
- **Azure:** Web App `app-notekeeper-backend`, plano `pp-notekeeper-backend` e grupo `rg-notekeeper-backend` já existentes; a única mutação prévia ao deploy é a escrita dos dois App Settings e a aplicação das migrations existentes (`InitialCreate`, `AddNoteChecklistItems`, `AddNoteEvent`) no banco de produção.
- **Segredos:** nenhum segredo novo é criado; é reutilizado o secret `AZURESQL_CONNECTIONSTRING` já presente no repositório remoto, sempre mascarado pelo GitHub Actions.
- **Dependências:** nenhuma nova dependência de aplicação; `dotnet-ef` 10.0.16 é instalado apenas no runner, alinhado à versão já usada nos projetos.
- **Pré-condição operacional:** o runner do GitHub Actions precisa conseguir se conectar ao Azure SQL (`notekeeper-sql-prod`). Se a regra de firewall do servidor bloquear o runner, a migração falha antes do deploy — esse bloqueio é tratado como pré-condição a validar na implementação, não como motivo para publicar sem migrar.
- **Riscos registrados:** mudar App Settings reinicia o App Service; a janela entre migrar e publicar exige migrations compatíveis com a versão em execução; a aplicação continua sem autenticação, como definido no PRD/TDD para o MVP.
