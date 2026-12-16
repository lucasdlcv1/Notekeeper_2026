# Design

## Context

Ver `proposal.md` — Why. O estado atual que esta proposta precisa respeitar:

- O workflow `.github/workflows/main_app-notekeeper-backend.yml` tem dois jobs: `build` (Windows, .NET `10.x`, `dotnet build`/`publish -c Release` e upload do artefato `.net-app`) e `deploy` (download do artefato, `azure/login` via OIDC e `azure/webapps-deploy@v3` para o slot `Production`). O job `deploy` não faz checkout nem setup do .NET.
- O `Program.cs` atual só chama `DatabaseInitializer.InitializeDevelopmentAsync` dentro de `if (app.Environment.IsDevelopment())` — migrations e seed automáticos são exclusivos de Development, e o TDD (§6.8) já determina: em produção, migrations devem ser aplicadas explicitamente no deploy.
- A `DependencyInjection` da Infrastructure lê `ConnectionStrings:DefaultConnection`; o `appsettings.json` publicado contém apenas o padrão LocalDB. Sem uma variável de ambiente no Azure, a aplicação publicada tentaria conectar no LocalDB inexistente no App Service.
- Existem três migrations versionadas e aditivas: `InitialCreate`, `AddNoteChecklistItems` e `AddNoteEvent`.
- Os recursos já existem (imagem do portal): grupo `rg-notekeeper-backend`; Web App `app-notekeeper-backend` e plano `pp-notekeeper-backend` em Canada Central; SQL Server `notekeeper-sql-prod` e banco `free-sql-db-5449137` em Central US; identidade gerenciada do Web App presente, mas não usada nesta proposta.
- O repositório remoto já possui o secret `AZURESQL_CONNECTIONSTRING` com a connection string do banco de produção.

## Goals / Non-Goals

**Goals:**

- Separar o workflow atual em `.github/workflows/ci.yml` (build e artefato, sem segredos) e `.github/workflows/cd.yml` (deploy), com o CD disparando somente após o CI concluir com sucesso, e inserir no job `deploy`, antes do `webapps-deploy`, a configuração dos App Settings e a aplicação das migrations de produção, nessa ordem.
- Fazer qualquer falha dessas etapas impedir a publicação do pacote, sem rollback automático de schema.
- Reutilizar o secret e os recursos existentes, sem tocar em código da aplicação, migrations ou infraestrutura.

**Non-Goals:**

- Migração automática no startup em Production, staging slot/swap, IaC, domínio personalizado, autenticação, Key Vault, autenticação do SQL via identidade gerenciada e automação de firewall do Azure SQL.

## Decisions

### Ordem dos passos no job de deploy

O job `deploy` passa a executar, nesta sequência:

1. **Novo:** checkout no `head_sha` da execução do CI (antes do download: o `git clean` padrão do checkout removeria os arquivos do artefato do workspace);
2. Download do artefato `.net-app` **da execução do CI que disparou o CD** (`run-id` + token) para a subpasta `app/` (ver a decisão CI/CD abaixo);
3. Login no Azure via OIDC (existente);
4. **Novo:** validar que o secret de conexão está presente e não vazio;
5. **Novo:** configurar os App Settings do Web App;
6. **Novo:** setup do .NET e `dotnet ef database update`;
7. Deploy do pacote a partir de `app/` (existente, com `package:` ajustado para a subpasta).

Configurar antes de migrar faz as falhas de credencial/configuração aparecerem antes de qualquer alteração no banco. A migração usa o secret diretamente (via variável de ambiente do passo), portanto não depende de o App Service já ter reiniciado com o novo App Setting. Como nenhuma etapa nova tem `continue-on-error`, a semântica padrão do GitHub Actions já garante o *fail-fast*: qualquer passo que falha encerra o job antes do deploy.

**Alternativa descartada:** migrar antes de configurar os App Settings. Também funcionaria (a migração usa o secret), mas uma falha de configuração só apareceria depois de o schema já ter sido alterado.

### Separação CI/CD: `ci.yml` constrói, `cd.yml` publica somente após o sucesso do CI

O arquivo único atual é dividido em dois workflows:

- **`.github/workflows/ci.yml`** (novo, `name: CI`): recebe o job `build` atual sem mudar seus passos (checkout, setup do .NET `10.x`, build, publish e upload do artefato `.net-app`), com gatilhos `push` e `pull_request` para `main` e `workflow_dispatch`, e permissão mínima `contents: read`. Nenhum login no Azure, secret de produção ou passo de deploy entra neste arquivo — pull requests validam o código sem tocar a Azure.
- **`.github/workflows/cd.yml`** (renomeado do arquivo atual com `git mv`, preservando o histórico; `name: CD`): fica apenas com o job `deploy` editado. Fora os textos desta change que descrevem a própria separação, nenhum outro arquivo de workflow, código ou documentação referencia o nome antigo (confirmado por busca textual). O vínculo exibido no Deployment Center do portal pode continuar apontando para o caminho antigo até ser atualizado, mas o deploy em si não depende dele.

A dependência entre os dois é por evento, não por `needs` (que só existe entre jobs de um mesmo workflow):

- `cd.yml` dispara com `on.workflow_run` (`workflows: ["CI"]`, `types: [completed]`, `branches: [main]`). Como `completed` também dispara em falha e cancelamento, o job `deploy` tem guarda no nível do job (`if`) exigindo `github.event.workflow_run.conclusion == 'success'` **e** evento `push` ou `workflow_dispatch` do CI — o segundo termo impede que um CI de pull request bem-sucedido publique em produção, mantendo o disparo manual do CI como caminho de reexecução. Com outra conclusão, o job nem inicia: não há download, migração nem deploy.
- O artefato é baixado **da execução do CI que originou o evento**, com `actions/download-artifact@v4` recebendo `run-id: ${{ github.event.workflow_run.id }}` e `github-token: ${{ secrets.GITHUB_TOKEN }}` (download entre execuções exige ambos); as permissões do job passam a incluir `actions: read`, além de `contents: read` e `id-token: write`, já existentes.
- O checkout do passo de migração usa `ref: ${{ github.event.workflow_run.head_sha }}`, o mesmo commit que o CI compilou: sem isso, um `actions/checkout` comum em evento `workflow_run` verificaria a branch padrão no momento do CD, que pode ter avançado desde o CI — artefato e migrations sempre correspondem ao código validado.
- O CD não ganha `workflow_dispatch` próprio: um disparo manual parte do CI (`workflow_dispatch` na `main`), e o sucesso dele encadeia o CD normalmente para reexecutar a cadeia no commit atual da branch.

**Alternativas descartadas:**

- *Manter build+deploy em um único `cd.yml` com `needs`* (como hoje): a dependência já existiria dentro do arquivo, mas o pedido é separar CI e CD em workflows próprios — com gatilhos e permissões distintos (o CI roda em pull request sem segredos; só o CD recebe OIDC e o secret do banco).
- *Workflow reutilizável* (`ci.yml` com `workflow_call`, chamado pelo `cd.yml`): criaria a dependência num único run, mas definir o `cd.yml` com gatilho próprio (`push` em `main`) duplicaria o CI que já roda sozinho em `push`/`pull_request`, e exigiria desenhar inputs/saídas de artefato entre chamador e chamado sem ganho para este pipeline.
- *CD com `workflow_dispatch` manual* após o CI: permitiria publicar sem o CI mais recente ter passado; a reexecução manual continua possível disparando o CI na branch principal.

### App Settings via Azure CLI, com somente as duas chaves necessárias

Após o `azure/login` já existente, um passo `az webapp config appsettings set` define no Web App `app-notekeeper-backend`, no grupo `rg-notekeeper-backend`:

- `ConnectionStrings__DefaultConnection` — a partir de `AZURESQL_CONNECTIONSTRING`;
- `ASPNETCORE_ENVIRONMENT` — `Production`.

É um conjunto mínimo e derivado do código: a primeira chave é a que a Infrastructure lê (e a variável de ambiente tem precedência sobre o LocalDB do `appsettings.json` publicado, conforme a ordem de provedores do `WebApplication.CreateBuilder`); a segunda torna explícito o ambiente que o App Service já assumiria por padrão e protege o gate `IsDevelopment()` do seed. `AllowedHosts` permanece o `*` do `appsettings.json` nesta primeira publicação — restringir para o hostname `azurewebsites.net` fica adiado até haver decisão sobre domínio personalizado.

Detalhes de segurança do passo:

- o secret entra apenas como variável de ambiente do passo (`env:`), nunca interpolado diretamente no script `run:` nem impresso com `echo`;
- o valor é passado ao `az` por meio dessa variável, preservando caracteres especiais de connection strings (`;`, `=`, espaços);
- `--output none` suprime o JSON de retorno do Azure, que ecoaria os valores configurados;
- a troca de App Settings reinicia o App Service — efeito esperado e anterior ao deploy.

**Alternativas descartadas:** a action `azure/appservice-settings` com arquivo JSON gerado no pipeline (exige montar um arquivo temporário com o segredo, passo a mais e de maior risco de vazamento); configuração manual no portal a cada deploy (não repetível nem versionada); `appsettings.Production.json` versionado (colocaria o segredo no repositório); referências ao Key Vault ou identidade gerenciada (mudariam o modelo de autenticação do banco, fora do escopo).

### Validação do secret antes de qualquer efeito colateral

Um passo inicial verifica `AZURESQL_CONNECTIONSTRING` com `IsNullOrWhiteSpace` e falha com mensagem genérica, sem imprimir o valor. Isso converte o erro silencioso de uma connection string vazia (que hoje cairia no LocalDB publicado) em falha clara e precoce do pipeline, antes de configurar o Web App ou tocar no banco.

### Migrations com `dotnet ef database update` no runner

O job `deploy` ganha `actions/checkout@v4` com `ref` no `head_sha` da execução do CI (o mesmo commit que gerou o artefato), `actions/setup-dotnet@v4` com `10.x` (idem ao CI) e a instalação da ferramenta `dotnet-ef` **fixada em 10.0.16**, a mesma versão dos pacotes EF Core dos projetos. A migração roda com:

- `ConnectionStrings__DefaultConnection` = secret, como variável de ambiente do passo;
- `ASPNETCORE_ENVIRONMENT` = `Production`, para o contexto de design-time não carregar `appsettings.Development.json` nem user secrets;
- `dotnet ef database update --project src/NoteKeeper.Infrastructure --startup-project src/NoteKeeper.Web`, sem argumento `--connection`.

Não passar `--connection` evita o segredo na linha de comando e nos logs; a variável de ambiente tem precedência sobre o `appsettings.json` e garante que o alvo é o Azure SQL, nunca o LocalDB. É o mesmo comando manual já documentado no README/TDD, agora automatizado. Sem alvo de versão, o comando executa apenas as migrations de subida pendentes — nunca um `Down`.

**Alternativas descartadas:**

- *Migration bundle* (`dotnet ef migrations bundle`) gerado no job `build` e executado no `deploy`: aplicaria exatamente o código compilado no artefato e evitaria o checkout no deploy, mas introduz um segundo artefato, um executável autocontido maior e uma resolução de connection string em runtime menos transparente; como o checkout no CD já fixa o `head_sha` do CI, o ganho não compensa a complexidade agora (fica como alternativa registrada).
- *Migrar no startup em Production* (`MigrateAsync` fora do gate de Development): contradiz o TDD §6.8, removeria a barreira "migrar antes de publicar" (o pacote novo já estaria no lugar quando a migração falhasse) e executaria a cada cold start; descartado.
- *SQL script* (`dotnet ef migrations script`) aplicado via `sqlcmd`: troca a ferramenta versionada por um cliente SQL adicional no runner, sem vantagem sobre o comando já usado no projeto.

### Conectividade do runner com o Azure SQL como pré-condição verificável

Não se assume que a regra "Allow Azure services" do SQL Server libera os runners hospedados do GitHub Actions — endereços de egress do serviço são rotativos e não pertencem à assinatura do aluno. Por isso a primeira execução real do pipeline é a verificação: se o passo de migração falhar por conexão/firewall, o job encerra **antes** do deploy e a implementação para nessa decisão, em vez de publicar sem migrar.

**Alternativas registradas para esse caso (somente se o bloqueio se confirmar):** regra temporária de firewall criada e removida ao redor da migração; runner self-hosted dentro da Azure; bundle executado a partir de dentro do Azure; ou, por último, migração no startup — qualquer uma delas muda as tasks e volta para decisão antes de ser implementada. Nenhuma regra permanente ampla de firewall é proposta.

### Escopo contido: código, build e slot intocados

Nenhuma alteração em `Program.cs`, `DbContext`, migrations ou `appsettings.json`: a sobreposição por variável de ambiente resolve a connection string, e o gate `IsDevelopment()` existente continua isolando seed/migração automática ao ambiente local. O job `build` é preservado integralmente, apenas movido para o `ci.yml`; a única exceção admitida é ajustar o `dotnet publish` no CI para o projeto Web caso a validação do artefato mostre que a saída publicada não é a do `NoteKeeper.Web`. O deploy continua direto no slot `Production`, sem slot de staging — criar um slot e o fluxo de swap é infraestrutura nova, fora do pedido e dos recursos atuais.

## Risks / Trade-offs

- **`workflow_run` também dispara em falha/cancelamento do CI** → a guarda `conclusion == 'success'` + evento `push`/`workflow_dispatch` no job `deploy` faz o CD não iniciar nesses casos; conferir na primeira execução e no CI de pull request.
- **`main` avança entre o CI e o CD** → artefato baixado pelo `run-id` do CI e checkout fixado no `head_sha` dela, nunca no estado atual da branch.
- **Segredos em evento `workflow_run`** → o CD só recebe o secret/OIDC quando o CI disparador é de `push` ou disparo manual na `main` do próprio repositório; CI de pull request (inclusive de fork, sem segredos) é barrado pela guarda e pelo filtro de branch — o CI, por desenho, não usa nenhum segredo.
- **Firewall do Azure SQL bloqueia o runner do GitHub Actions** → a migração falha antes do deploy (direção segura); a primeira execução valida a pré-condição e, se bloquear, a decisão volta ao usuário antes de qualquer alternativa.
- **Segredo exposto em log ou linha de comando** → secret somente via `env:` do passo, sem `--connection`, sem `echo`, `--output none` no `az` e mascaramento padrão do GitHub Actions; conferir os logs da primeira execução.
- **Schema à frente do código durante a janela migração→deploy** → as migrations atuais são aditivas (criam tabelas/colunas/índices novos); a disciplina de manter migrations de transição aditivas (expandir antes de contrair) passa a ser requisito de qualquer migration futura.
- **Falha parcial no meio de uma migration** → o deploy já está bloqueado pelo fail-fast; não há `Down` automático — o diagnóstico usa o histórico `__EFMigrationsHistory` e a correção é uma nova execução após o ajuste.
- **Reinício do App Service ao salvar os App Settings** → breve e esperado (ocorre antes do novo pacote); na primeira publicação não há versão anterior em uso.
- **Regiões divergentes dos recursos existentes** (App Service em Canada Central, SQL em Central US) → mantidas como estão; o impacto é latência em uma aplicação pessoal de usuário único e qualquer realinhamento de região está fora de escopo.
- **Aplicação sem autenticação acessível pela Internet** → risco preexistente do PRD/TDD (uso local/rede confiável) que a publicação torna concreto; esta change não adiciona autenticação e registra o risco na documentação.

## Migration Plan

1. Confirmar no GitHub que o secret `AZURESQL_CONNECTIONSTRING` existe e conferir no portal grupo, Web App, SQL Server e banco (conforme a imagem) e o estado atual do firewall do SQL Server.
2. Criar `.github/workflows/ci.yml` com o job `build` atual; renomear o arquivo antigo para `.github/workflows/cd.yml` (`git mv`), remover o job `build` dele e editar apenas o job `deploy`: gatilho `workflow_run` do `CI` concluído na `main` com guarda de sucesso/`push`, download do artefato da execução do CI, login (existente) → validar secret → App Settings → checkout no `head_sha`/setup/`dotnet-ef` → `database update` → deploy (existente).
3. Validar a sintaxe dos dois YAMLs e executar `dotnet build` localmente para confirmar que nada no código mudou.
4. Publicar com um push em `main` contendo a mudança: o CI executa e, ao concluir com sucesso, o CD é disparado automaticamente; acompanhar as duas execuções e os passos do CD.
5. Pós-deploy: conferir os App Settings no portal, as três linhas em `__EFMigrationsHistory` no Azure SQL, o acesso a `/Notes` e um criar/excluir de categoria e nota de teste, confirmando a ausência de dados de exemplo do seed.
6. Rollback: se o CD falhar após a migração, corrigir e reexecutar (o schema já migrado é compatível, e um novo `workflow_dispatch` do CI na `main` encadeia outro CD); se a nova versão apresentar defeito, fazer a `main` apontar para o commit anterior (novo push com revert/reset) para um novo ciclo CI → CD — sem `Down` automático em nenhuma hipótese.

## Open Questions

- A conectividade entre o runner hospedado do GitHub Actions e o Azure SQL `notekeeper-sql-prod` só pode ser confirmada na primeira execução real do pipeline; se o firewall bloquear, as alternativas registradas em *Conectividade do runner* voltam para decisão antes de implementar qualquer uma delas (as specs — falhar sem publicar — não mudam).
- `AllowedHosts` permanece `*` nesta primeira publicação; restringir para o hostname do Azure, ou para um domínio futuro, é decisão posterior e não bloqueia esta change.
