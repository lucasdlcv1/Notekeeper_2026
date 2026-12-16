# Tasks

## 1. Pré-condições: secret, recursos e versões

- [ ] 1.1 Confirmar que o secret `AZURESQL_CONNECTIONSTRING` existe nas Settings do repositório remoto (apenas o nome, nunca o valor); verificado pela lista de secrets do GitHub — se estiver ausente, interromper e criá-lo antes de qualquer edição do workflow
- [ ] 1.2 Confirmar no portal os nomes reais do grupo `rg-notekeeper-backend`, do Web App `app-notekeeper-backend`, do SQL Server `notekeeper-sql-prod` e do banco `free-sql-db-5449137`, registrando o estado atual das regras de firewall do SQL Server; verificado pela conferência dos valores no portal com os que serão usados no workflow
- [ ] 1.3 Confirmar as três migrations versionadas (`InitialCreate`, `AddNoteChecklistItems`, `AddNoteEvent`) e a versão 10.0.16 dos pacotes EF Core nos projetos; verificado pela listagem de `src/NoteKeeper.Infrastructure/Migrations` e pela leitura dos `.csproj`

## 2. Workflows: separar CI/CD, validar o secret e configurar App Settings

- [ ] 2.1 Criar `.github/workflows/ci.yml` (`name: CI`) extraindo o job `build` atual sem mudar seus passos (checkout, setup do .NET `10.x`, `dotnet build -c Release`, `dotnet publish`, upload do artefato `.net-app`), com gatilhos `push` e `pull_request` para `main` e `workflow_dispatch`, permissão `contents: read` e nenhum login no Azure, secret ou passo de deploy; verificado pela leitura do YAML e pela ausência de `azure/login`, `webapps-deploy` e referências a secrets nesse arquivo
- [ ] 2.2 Renomear `.github/workflows/main_app-notekeeper-backend.yml` para `.github/workflows/cd.yml` com `git mv`, remover o job `build` do arquivo renomeado e trocar o gatilho do CD para `workflow_run` do workflow `CI` concluído na branch `main`, com guarda no job `deploy` exigindo conclusão `success` e evento `push`/`workflow_dispatch` do CI, permissões `contents: read` + `actions: read` + `id-token: write`, `name: CD` e download do artefato `.net-app` da execução disparadora (`run-id` + `github-token`); verificado pela leitura dos dois YAMLs (CI sem deploy, CD sem `build` e sem `workflow_dispatch` próprio) e pela ausência do caminho antigo nos demais arquivos de workflow, código e documentação (fora os textos desta change que descrevem a separação)
- [ ] 2.3 Adicionar ao job `deploy` de `cd.yml`, após o `azure/login` existente, um passo de validação que recebe `AZURESQL_CONNECTIONSTRING` apenas via `env:` e falha com mensagem genérica se o valor estiver vazio ou só com espaços, sem imprimir o segredo; verificado pela leitura do YAML e pela ausência de `echo` do valor e de interpolação direta de secret no script
- [ ] 2.4 Adicionar o passo `az webapp config appsettings set` para o Web App `app-notekeeper-backend` no grupo `rg-notekeeper-backend`, definindo `ConnectionStrings__DefaultConnection` (a partir da variável de ambiente do passo) e `ASPNETCORE_ENVIRONMENT=Production`, com `--output none` e sem `continue-on-error`; verificado pela ordem dos passos no YAML do CD (download do CI → login → validação → App Settings → deploy) e pela ausência do valor literal do segredo no arquivo versionado

## 3. Workflow: migrations de produção antes do deploy

- [ ] 3.1 Adicionar ao job `deploy` do CD os passos `actions/checkout@v4` com `ref: ${{ github.event.workflow_run.head_sha }}`, `actions/setup-dotnet@v4` com `10.x` (idem ao CI) e a instalação global do `dotnet-ef` fixada em `10.0.16`; verificado pela leitura do YAML e pela conferência da versão com os pacotes EF Core dos projetos (tarefa 1.3)
- [ ] 3.2 Adicionar o passo de migração `dotnet ef database update --project src/NoteKeeper.Infrastructure --startup-project src/NoteKeeper.Web` com `ConnectionStrings__DefaultConnection` e `ASPNETCORE_ENVIRONMENT=Production` vindos de `env:` do passo, sem argumento `--connection`, sem alvo de versão/`Down` e sem `continue-on-error`, posicionado antes do passo `Deploy to Azure Web App`; verificado pela leitura do YAML (ordem e ausência dos padrões proibidos)
- [ ] 3.3 Validar que o artefato `.net-app` publicado pelo CI contém a saída do `NoteKeeper.Web` (executável/DLL de entrada e `wwwroot`) e que o CD baixa exatamente esse artefato da execução do CI; verificado pela listagem do artefato de uma execução anterior ou de um `dotnet publish` local em pasta temporária, conferindo o mesmo nome de artefato nos uploads/downloads dos dois arquivos — somente se a saída estiver errada, ajustar o `publish` do CI para o `.csproj` do Web, mantendo a alteração mínima

## 4. Validação local e documentação do fluxo

- [ ] 4.1 Validar a sintaxe dos dois workflows (`.github/workflows/ci.yml` e `.github/workflows/cd.yml`) com um parser YAML (ou actionlint, se disponível) e executar `dotnet build` na solução; verificado pelo parser sem erros nos dois arquivos, pela existência de exatamente esses dois arquivos em `.github/workflows/`, pela presença do gatilho `workflow_run` + guarda de sucesso no CD e pelo build limpo, confirmando que nenhum arquivo de código foi alterado
- [ ] 4.2 Atualizar o README com a seção de publicação na Azure: caminhos `ci.yml`/`cd.yml`, cadeia CI (`push`/`pull_request`/`workflow_dispatch`) → CD somente após sucesso, recursos existentes, secret `AZURESQL_CONNECTIONSTRING`, ordem App Settings → migrations → deploy e a pré-condição de conectividade do runner com o Azure SQL; verificado pela leitura da seção e pela conferência dos nomes com a tarefa 1.2
- [ ] 4.3 Atualizar o TDD (§6.8 e riscos) registrando que em produção as migrations são aplicadas explicitamente pelo CD antes do deploy e somente após o CI concluir com sucesso, que o seed continua restrito a Development e que o valor de produção nunca é versionado; verificado pela leitura das seções alteradas

## 5. Primeira publicação em produção

- [ ] 5.1 Publicar com um push em `main` contendo a mudança e acompanhar a cadeia: execução do CI concluída com sucesso disparando automaticamente o CD, que baixa o artefato dessa execução do CI; verificado pela aba Actions mostrando CI → CD encadeados no mesmo commit e pelos logs do CD em ordem (download do artefato do CI, validação do secret, App Settings, migrations aplicadas, deploy concluído) — sem o valor da connection string em nenhum log
- [ ] 5.2 Confirmar a guarda de dependência nos caminhos negativos sem publicar código quebrado em `main`: uma execução do CI de pull request bem-sucedida não dispara deploy, e uma execução do CI com falha/cancelamento (natural ou de pull request) também não publica; verificado pela ausência/skip do job `deploy` do CD nessas execuções na aba Actions e, complementarmente, pela guarda `conclusion`/`event` no YAML do `cd.yml` — sem induzir falha proposital em `main`
- [ ] 5.3 Se o passo de migração do CD falhar por conexão/firewall do Azure SQL, interromper nesta tarefa: registrar o erro, não publicar manualmente, não aplicar a migração com outra ferramenta e não recorrer à migração no startup — voltar ao usuário para decidir entre as alternativas registradas no design; verificado pela classificação do erro nos logs antes de qualquer workaround
- [ ] 5.4 Confirmar no banco `free-sql-db-5449137` as três migrations aplicadas em `__EFMigrationsHistory` e a existência das tabelas `Notes`, `Categories`, `NoteCategories` e `NoteChecklistItems`; verificado por consulta ao Azure SQL (portal/SSMS)
- [ ] 5.5 Confirmar no portal que `ConnectionStrings__DefaultConnection` e `ASPNETCORE_ENVIRONMENT=Production` constam nos App Settings do Web App e acessar a aplicação publicada em `/Notes`; verificado pela tela de App Settings e pela listagem abrindo normalmente, vazia e sem nenhuma categoria/nota de exemplo do seed
- [ ] 5.6 Executar um smoke test de escrita em produção: criar uma categoria e uma nota, recarregar, desconectar/reconectar a aplicação e confirmar a persistência; ao final, excluir a nota de teste; verificado pela listagem após recarga e reinício
- [ ] 5.7 Disparar o CI manualmente pela segunda vez (a partir da `main`) e confirmar a idempotência da cadeia: o sucesso encadeia um novo CD com App Settings reaplicados sem duplicidade, nenhuma migration pendente e deploy concluído; verificado pelos logs da segunda cadeia CI → CD e pela nova consulta a `__EFMigrationsHistory` sem linhas novas

## 6. Fechamento da change

- [ ] 6.1 Registrar no README/TDD o resultado da primeira publicação (data, cadeia CI → CD, migrations aplicadas, guarda negativa, smoke test e segunda execução idempotente) e adicionar os itens de CI/CD ao checklist de validação manual do TDD; verificado pela leitura dos documentos atualizados
- [ ] 6.2 Executar `openspec validate "publicacao-azure-app-service" --strict` e `openspec validate --specs --strict`; verificado pela saída sem erros
- [ ] 6.3 Revisar o diff final confirmando que as únicas alterações são o novo workflow `ci.yml`, a renomeação do workflow atual para `cd.yml` com a guarda de dependência do CI e a edição do job `deploy`, a documentação e os artefatos desta change — sem tocar em `Program.cs`, `appsettings.json` versionado, migrations ou código de aplicação; verificado por `git status`/`git diff`

## Workflow follow-up

- Arquivar a change após a primeira publicação validada, consolidando a nova capability `azure-deployment` nas specs principais.
- Verificar o resultado arquivado com `openspec validate --specs --strict`.
