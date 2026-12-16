# NoteKeeper

Aplicação web pessoal para registrar notas rápidas com prioridade (**Baixa**, **Média** ou **Alta**) e organizá-las em categorias reutilizáveis. A lista de notas pode ser filtrada por uma ou várias categorias, com semântica **OU**: a nota aparece se tiver pelo menos uma das categorias selecionadas.

As notas são exibidas como post-its com descrição e cor por prioridade, aceitam checklist opcional com percentual de conclusão e podem ser marcadas diretamente na listagem. A aplicação abre diretamente na seção de notas, usa ícones nas ações principais, segue o tema claro ou escuro do sistema com alternância manual entre Sistema, Claro e Escuro, e oferece um filtro de categorias compacto com busca: categorias selecionadas ficam fixas e destacadas enquanto o usuário procura outras. O filtro é dinâmico — aplica ao clicar em categorias ou no período pelo mini-calendário, sem botão Filtrar —, exibe por espaço apenas as selecionadas e as mais recentes (as demais surgem na busca), e os avisos de notificação na página aparecem fixos no canto inferior esquerdo.

A fase de features adicionais agrega agenda às notas: data e horário opcionais de evento (sem horário = dia inteiro), filtro de notas por dia específico ou período inclusivo, aba **Calendário** com visão mensal começando na segunda-feira e notificações no navegador com antecedência configurável por nota (5, 15, 30 minutos, 1 hora ou 1 dia), exibidas enquanto a aplicação estiver aberta e com aviso visual na página como alternativa.

> **Status:** Fase de features adicionais (Agenda, calendário e notificações) implementada; Fases 6 (homologação e aceite) e 7 (evolução pós-MVP) adiadas.

## Stack

| Item | Escolha |
|------|---------|
| Plataforma | .NET 10 / ASP.NET Core MVC |
| Views | Razor Views (server-rendered, sem SPA) |
| Persistência | EF Core 10 + SQL Server 2022 |
| Validação | FluentValidation 12 |
| Arquitetura | Clean Architecture em quatro projetos |
| Interface | Português do Brasil |
| Usuário | Único, sem login |

## Arquitetura

As dependências apontam para dentro:

```text
NoteKeeper.Web (MVC) ──► NoteKeeper.Application ──► NoteKeeper.Domain
        │                        ▲
        └──► NoteKeeper.Infrastructure ──┘
```

| Projeto | Responsabilidade |
|---------|------------------|
| `NoteKeeper.Domain` | Entidades, enum de prioridade e invariantes. Sem dependências de infraestrutura. |
| `NoteKeeper.Application` | Casos de uso, DTOs, validadores e interfaces (portas). |
| `NoteKeeper.Infrastructure` | `DbContext`, mapeamentos, repositórios, migrations e seed. |
| `NoteKeeper.Web` | Controllers, view models, views Razor, CSS/JS e composição de DI. É o único ponto de entrada. |

## Estrutura

```text
Notekeeper_2026/
├─ NoteKeeper.slnx
├─ src/
│  ├─ NoteKeeper.Domain/
│  ├─ NoteKeeper.Application/
│  ├─ NoteKeeper.Infrastructure/
│  └─ NoteKeeper.Web/
├─ docs/
│  ├─ prd.md
│  └─ tdd.md
└─ README.md
```

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download) (testado com 10.0.405)
- SQL Server 2022 — via Docker (recomendado) ou LocalDB
- `dotnet-ef` 10.0.16 (opcional, para migrations)

## Como rodar

1. Restaure e compile a solução:

   ```powershell
   dotnet build NoteKeeper.slnx
   ```

2. Suba o SQL Server em Docker (pule se for usar LocalDB):

   ```powershell
   docker run -d --name notekeeper-sql `
     -e "ACCEPT_EULA=Y" `
     -e "MSSQL_SA_PASSWORD=<sua-senha-forte>" `
     -e "MSSQL_COLLATION=SQL_Latin1_General_CP1_CI_AS" `
     -p 1433:1433 `
     -v notekeeper-sql-data:/var/opt/mssql `
     mcr.microsoft.com/mssql/server:2022-latest
   ```

3. Configure a connection string de desenvolvimento em **user secrets** (não versionada):

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" `
     "Server=localhost,1433;Database=NoteKeeperDb;User Id=sa;Password=<sua-senha-forte>;TrustServerCertificate=True;MultipleActiveResultSets=True" `
     --project src/NoteKeeper.Web
   ```

   O `appsettings.json` mantém a string padrão de LocalDB para quem não usa Docker.

4. Execute a aplicação:

   ```powershell
   dotnet run --project src/NoteKeeper.Web
   ```

   Acesse `http://localhost:5116` (ou `https://localhost:7136`). Em **Development**, a aplicação aplica migrations pendentes e executa o seed na inicialização. Em banco vazio, são criadas as categorias Trabalho, Pessoal e Estudos e seis notas simples de exemplo, sem checklists.

   Para aplicar migrations manualmente (necessário em produção ou para depuração):

   ```powershell
   $env:ASPNETCORE_ENVIRONMENT = "Development"

   dotnet ef database update `
     --project src/NoteKeeper.Infrastructure `
     --startup-project src/NoteKeeper.Web
   ```

## Banco de dados

- O banco `NoteKeeperDb` é criado pela migration `InitialCreate` da Fase 1.
- A migration `AddNoteChecklistItems` da Fase 5 cria a tabela `NoteChecklistItems`, com FK em cascata para `Notes` e índice por `(NoteId, Ordem)`, sem alterar as colunas existentes de `Notes`.
- A migration `AddNoteEvent` adiciona `DataEvento` (`date`), `HoraEvento` (`time(0)`) e `AvisoMinutosAntes` (`int`) opcionais em `Notes`, além do índice `(IsDeleted, DataEvento)`. Notas existentes permanecem sem evento e sem notificação.
- Em **Development**, migrations pendentes e o seed são aplicados automaticamente no startup. O seed é idempotente: só popula quando não há notas nem categorias e não roda fora de Development. Em produção, o CD aplica as migrations explicitamente antes do deploy (ver [Publicação na Azure](#publicação-na-azure)).
- A collation do servidor deve ser **case-insensitive** (`SQL_Latin1_General_CP1_CI_AS`), garantindo a regra de título único de categoria sem diferenciar maiúsculas de minúsculas. O mapeamento também fixa essa collation nas colunas de texto, para não depender apenas do ambiente.
- Para criar/aplicar migrations manualmente, carregue primeiro o ambiente de Development (necessário para os user secrets):

  ```powershell
  $env:ASPNETCORE_ENVIRONMENT = "Development"

  dotnet ef migrations add <NomeDaMigration> `
    --project src/NoteKeeper.Infrastructure `
    --startup-project src/NoteKeeper.Web `
    --output-dir Migrations

  dotnet ef database update `
    --project src/NoteKeeper.Infrastructure `
    --startup-project src/NoteKeeper.Web
  ```

## Publicação na Azure

A publicação em produção é automática e separada em dois workflows do GitHub Actions:

| Workflow | Arquivo | Quando roda | O que faz |
|----------|---------|-------------|-----------|
| CI | `.github/workflows/ci.yml` | `push` e `pull_request` para `main`, ou disparo manual | Compila em Release, publica o artefato `.net-app` e não acessa a Azure nem segredos de produção |
| CD | `.github/workflows/cd.yml` | Somente quando o CI conclui **com sucesso** em `push` na `main` ou disparo manual dela | Baixa o artefato da execução do CI, configura a aplicação e publica no Web App |

Recursos existentes no grupo `rg-notekeeper-backend`: Web App `app-notekeeper-backend` (slot `Production`, Canada Central), plano `pp-notekeeper-backend`, SQL Server `notekeeper-sql-prod` e banco `free-sql-db-5449137` (Central US).

Antes de enviar o novo pacote, o CD executa, nesta ordem:

1. Baixa o artefato `.net-app` exatamente da execução do CI que o disparou;
2. Valida que o secret `AZURESQL_CONNECTIONSTRING` (connection string do Azure SQL, cadastrado apenas nas Settings do repositório remoto — nunca versionado nem impresso nos logs) está presente;
3. Configura os App Settings `ConnectionStrings__DefaultConnection` (a partir do secret, sobrescrevendo o LocalDB do `appsettings.json` publicado) e `ASPNETCORE_ENVIRONMENT=Production`;
4. Aplica as migrations pendentes no banco de produção com `dotnet ef database update` (ferramenta 10.0.16), no commit da execução do CI;
5. Publica o pacote no Web App.

Se o CI falhar ou for cancelado, o CD não publica. Se a configuração ou a migração falhar, o deploy é interrompido, a versão em execução permanece e nenhuma migration de descida (`Down`) é aplicada automaticamente. O disparo manual é feito pelo **CI** na branch `main`; o sucesso dele encadeia um novo CD.

> **Pré-condição:** o runner do GitHub Actions precisa conseguir se conectar ao Azure SQL. Se o firewall do servidor bloquear o runner, o passo de migração falha antes do deploy — valide a conectividade na primeira execução e ajuste as regras do SQL Server (`notekeeper-sql-prod`) antes de insistir em publicar.

## Roadmap

| Fase | Entrega | Status |
|------|---------|--------|
| 0 | Solução, projetos, referências e pacotes | ✅ Concluída |
| 1 | Domínio e schema inicial (entidades, `DbContext`, migration) | ✅ Concluída |
| 2 | Categorias ponta a ponta | ✅ Concluída |
| 3 | Notas: núcleo e persistência | ✅ Concluída |
| 4 | Notas: interface e filtro OU | ✅ Concluída |
| 5 | Seed, integração, post-its, checklist e tema | ✅ Concluída |
| Adicional | Agenda, calendário e notificações | ✅ Implementada |
| 6 | Homologação e aceite | Adiada |
| 7 | Evolução pós-MVP (testes, busca, paginação, etc.) | Adiada |

A Fase 5 está implementada e validada manualmente: seed idempotente, startup automático em Development, abertura direta em notas, post-its, checklist opcional, tema automático/manual, ações com ícones, filtro de categorias compacto com busca e categorias selecionadas fixas, e interface revisada em PT-BR. Editar, excluir e tema usam somente ícone; no desktop, editar e excluir aparecem ao passar o mouse ou focar o item, e no mobile ficam sempre visíveis.

A Fase de features adicionais acrescenta evento único por nota (dia inteiro quando não há horário), filtro combinável de datas, calendário mensal e notificações no navegador com permissão explícita, deduplicação em `localStorage` e fallback visual na página. As Fases 6 e 7 ficam adiadas até a conclusão desta etapa.

## Documentação

- [PRD — Planejamento de Produto](docs/prd.md): visão, escopo, requisitos e regras de negócio.
- [TDD — Documento Técnico](docs/tdd.md): arquitetura, modelo de dados, comportamentos, riscos e roadmap detalhado.

## Observações

- Aplicação de **usuário único**, sem autenticação: execute apenas localmente ou em rede privada.
- Não há API pública, SPA ou projeto de frontend separado — todas as páginas são renderizadas no servidor pelo `NoteKeeper.Web`.
- Esta entrega não possui testes automatizados; a validação é feita pelo checklist manual do TDD. Testes com xUnit estão no roadmap pós-MVP.
- A exclusão de notas é lógica (`IsDeleted`); não há tela de lixeira/restauração no MVP.
- O checklist é opcional e armazenado em `NoteChecklistItems`; a nota continua válida sem itens.
- O tema é aplicado no navegador via `data-bs-theme` e `localStorage`; não há preferência armazenada no servidor.
- Notificações funcionam somente com a aplicação aberta (Web Notifications API + agendador no cliente). Sem permissão ou com notificações desativadas, o lembrete aparece como alerta dispensável na página. Eventos de dia inteiro usam 09:00 locais como referência do aviso.
- Data e horário do evento pertencem ao calendário local do usuário; não há recorrência, múltiplos eventos por nota, fuso por evento nem integração com calendários externos.
