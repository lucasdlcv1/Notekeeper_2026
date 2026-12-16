# NoteKeeper — Documento Técnico

**Status:** decisões consolidadas; Fases 0–5 concluídas; Fase de features adicionais implementada e validada manualmente; Fases 6 e 7 adiadas
**Última atualização:** 14/12/2026
**Documento de produto:** [prd.md](./prd.md)

Este documento centraliza as decisões técnicas do NoteKeeper: stack, arquitetura, modelo de dados, comportamentos esperados, riscos, critérios técnicos e a sequência de implementação. O [planejamento de produto](./prd.md) permanece como fonte para visão, escopo, requisitos funcionais e regras de negócio.

---

## 1. Contexto

NoteKeeper é uma aplicação web pessoal, de usuário único, para notas com título, descrição e prioridade, organizadas por categorias com relacionamento muitos-para-muitos. O MVP tem CRUD de notas e categorias e filtro de notas por uma ou mais categorias, com semântica **OU**.

As Fases 0 a 5 estão implementadas: solução, projetos, domínio, schema inicial, fluxo de categorias, núcleo/persistência de notas, interface com filtro OU, seed idempotente, inicialização automática em Development, post-its com descrição, checklist opcional com percentual e tema automático/manual. A **Fase de features adicionais** (Agenda, calendário e notificações) foi implementada e validada manualmente; as Fases 6 (homologação e aceite) e 7 (evolução pós-MVP) ficam adiadas até sua conclusão. As decisões abaixo orientam as próximas fases e devem ser revisadas caso o produto mude.

## 2. Restrições e premissas técnicas

| Item | Premissa |
|------|----------|
| Plataforma | .NET 10 com ASP.NET Core MVC e Razor Views. |
| Solução | `NoteKeeper.slnx`, com quatro projetos em `src/`. |
| Persistência | EF Core 10.0.16 + SQL Server 2022 (Docker em desenvolvimento; LocalDB como alternativa). |
| Validação | FluentValidation 12.x na camada Application. |
| Entrega | Server-rendered; sem API pública, sem SPA e sem projeto separado de frontend. |
| Frontend | Views, layout, CSS e JavaScript dentro de `NoteKeeper.Web`. |
| Usuário | Único, sem login ou permissões. |
| Testes | Sem testes automatizados nesta entrega; validação manual por checklist. |
| Interface | Português do Brasil. |
| Escopo | Filtro por categoria e por data de evento; sem busca textual, paginação ou ordenação configurável. |
| Agenda | Data/horário local do evento opcionais, um evento por nota, sem recorrência; notificações apenas com a aplicação aberta. |
| Banco | Um único banco local; sem multi-tenancy. |
| Versões | Não usar EF Core 11 (exige .NET 11); manter a linha 10.x compatível com o SDK. |

### 2.1 Ambiente de desenvolvimento

- SDK .NET 10 (testado com 10.0.405); EF Core tools 10.0.16.
- SQL Server 2022 em Docker (`notekeeper-sql`, volume `notekeeper-sql-data`) em `localhost,1433`, banco `NoteKeeperDb`, collation `SQL_Latin1_General_CP1_CI_AS` (case-insensitive).
- A senha e a connection string de desenvolvimento ficam em user secrets (`ConnectionStrings:DefaultConnection`), fora do repositório.
- LocalDB permanece como alternativa caso não haja Docker disponível.

## 3. Decisões técnicas consolidadas

| Tema | Decisão | Justificativa / consequência |
|------|---------|------------------------------|
| Plataforma | .NET 10 + ASP.NET Core MVC | Versão estável instalada; MVC atende ao modelo server-rendered sem infraestrutura adicional. |
| Estrutura | Clean Architecture em quatro projetos | `Domain`, `Application`, `Infrastructure` e `Web`, com dependências apontando para dentro. |
| Modelo de entrega | Server-rendered com Razor Views | Cada requisição renderiza HTML no servidor; não há SPA nem hidratação no cliente. |
| API pública | Nenhuma | As rotas MVC servem apenas as telas da própria aplicação; não há contrato JSON para consumo externo. |
| Frontend | Dentro de `NoteKeeper.Web` | Views, layout, CSS e JavaScript convivem com os controllers; não há build ou deploy separado. |
| Persistência | EF Core 10 + SQL Server 2022 | Migrations versionadas; collation CI confirmada (`SQL_Latin1_General_CP1_CI_AS`) e índice único para categorias. |
| Autenticação | Usuário único, sem login | Não há `UserId` no modelo; a aplicação não deve ser exposta publicamente. |
| Prioridade | Enum de 3 níveis, padrão Média | `Baixa`, `Media` e `Alta`; sem prioridade nula e fácil de exibir como etiqueta. |
| Filtro | OU (qualquer categoria) | A nota aparece se tiver ao menos uma categoria selecionada; sem seleção, todas são exibidas. |
| Exclusão de categoria | Desvincular das notas | `ON DELETE CASCADE` apenas na tabela de vínculo; notas nunca são apagadas em cascata. |
| Título de categoria | Único, ignorando caixa | Título aparado, validação amigável na Application e índice único no banco. |
| Escopo extra | Filtro por categoria e data | Sem busca textual, ordenação configurável ou paginação nesta entrega. |
| Evento da nota | `DateOnly?` + `TimeOnly?` locais | O evento é uma data/horário de calendário local; `TimeOnly` nulo representa dia inteiro e evita deslocamento de dia por fuso. |
| Calendário | Grade mensal server-rendered | Sem biblioteca externa; semana começa na segunda-feira e a navegação usa parâmetros de ano/mês na URL. |
| Notificações | Web Notifications API + `site.js` | Avisos enquanto a aplicação estiver aberta, com deduplicação em `localStorage` e fallback na página; sem Web Push nesta fase. |
| Validação | FluentValidation na Application | Regras independentes da UI e reutilizáveis; a Web traduz falhas para o `ModelState`. |
| Testes | Sem testes automatizados nesta entrega | Dívida técnica registrada; a entrega será validada pelo checklist manual. |
| Seed | Categorias e notas de exemplo | Facilita demonstrar o filtro desde a primeira execução; idempotente, sem checklists e restrito a Development. |
| Checklist | Entidade filha `NoteChecklistItem` | Itens ordenados com estado de conclusão; opcional e definido pela existência de itens. |
| Tema | Bootstrap `data-bs-theme` + `localStorage` | Segue o sistema por padrão e permite alternância manual persistente entre Sistema, Claro e Escuro. |
| Post-its | Cores por prioridade | Verde-menta (Baixa), amarelo (Média) e coral (Alta), com descrição preservada. |
| Auditoria | `CriadoEm`, `AtualizadoEm` e soft delete | Histórico básico e proteção contra exclusão acidental; sem tela de restauração no MVP. |
| Obrigatoriedade | Nenhum campo da nota é obrigatório | Formulário aceita nota vazia; a prioridade assume Média. Categoria exige título. |
| Identificadores | `int` com identity | Simples para aplicação local; chaves previsíveis e leves. |
| Ordenação | Data de criação decrescente | Lista fixa no MVP; prioridade é apenas visual. |
| Datas | UTC no banco, hora local na tela | Evita ambiguidade de fuso no armazenamento. |
| Enum no banco | Texto (`nvarchar(20)`) | Facilita leitura em consultas e depuração. |
| Erros de validação | `AppValidationException` → `ModelState` | O formulário é devolvido com mensagens, preservando os dados digitados. |
| Pacotes | EF Core 10.0.x + FluentValidation 12.x | Compatíveis com .NET 10; não usar EF Core 11 nesta solução. |

## 4. Arquitetura da solução

### 4.1 Projetos e dependências

```mermaid
flowchart TD
    Web["NoteKeeper.Web (MVC)"] --> App["NoteKeeper.Application"]
    Web --> Infra["NoteKeeper.Infrastructure"]
    Infra --> App
    Infra --> Domain["NoteKeeper.Domain"]
    App --> Domain
```

- `Domain` não referencia nenhum outro projeto nem pacotes de infraestrutura.
- `Application` depende apenas de `Domain` e concentra casos de uso, DTOs, validadores e interfaces (portas).
- `Infrastructure` implementa as portas com EF Core, contém o `DbContext`, mapeamentos, migrations e seed.
- `Web` é a raiz de composição: controllers, view models, views Razor, CSS/JS e registro de DI.
- `NoteKeeper.Web` é o **único ponto de entrada**: não existe projeto de API nem SPA separada.

### 4.2 Responsabilidades

| Camada | Responsabilidades |
|--------|-------------------|
| Domain | Entidades `Note`, `Category` e `NoteChecklistItem`, enum `NotePriority`, invariantes básicas. Sem EF Core, ASP.NET ou FluentValidation. |
| Application | Serviços de caso de uso (`NoteService`, `CategoryService`), DTOs, validadores FluentValidation, interfaces `INoteRepository` e `ICategoryRepository`. |
| Infrastructure | `NoteKeeperDbContext`, configurações de entidade, entidade de vínculo `NoteCategory`, repositórios concretos, migrations, seeder e inicializador de banco. |
| Web | Controllers, view models, views Razor, layout, CSS/JS, filtro de categorias e datas, post-its, checklist, tema, calendário mensal, avisos de notificação, confirmações de exclusão e composição de dependências. |

### 4.3 Estrutura de pastas prevista

```text
Notekeeper_2026/
├─ NoteKeeper.slnx
├─ src/
│  ├─ NoteKeeper.Domain/
│  │  ├─ Entities/
│  │  │  ├─ Note.cs
│  │  │  └─ Category.cs
│  │  └─ Enums/
│  │     └─ NotePriority.cs
│  ├─ NoteKeeper.Application/
│  │  ├─ Abstractions/
│  │  │  ├─ INoteRepository.cs
│  │  │  └─ ICategoryRepository.cs
│  │  ├─ Categories/
│  │  ├─ Notes/
│  │  ├─ Exceptions/
│  │  └─ DependencyInjection.cs
│  ├─ NoteKeeper.Infrastructure/
│  │  ├─ DependencyInjection.cs
│  │  ├─ Persistence/
│  │  │  ├─ NoteKeeperDbContext.cs
│  │  │  ├─ Entities/
│  │  │  │  └─ NoteCategory.cs
│  │  │  ├─ Configurations/
│  │  │  └─ Seed/
│  │  │     └─ NoteKeeperSeeder.cs
│  │  ├─ Repositories/
│  │  └─ Migrations/
│  └─ NoteKeeper.Web/
│     ├─ Controllers/ (Notes, Categories, Calendar, Home)
│     ├─ Models/ (Notes, Categories, Calendar)
│     ├─ ViewComponents/ (_Reminders)
│     ├─ Views/ (Notes, Categories, Calendar, Shared)
│     └─ wwwroot/
└─ docs/
```

### 4.4 Fluxo de uma requisição

```text
Navegador → Controller (Web) → Service (Application) → Validator (FluentValidation)
          → Repository (Application/Infrastructure) → DbContext → SQL Server
          ← ViewModel ← View Razor (HTML renderizado no servidor)
```

- O controller não acessa `DbContext` nem entidades de domínio diretamente; trabalha com DTOs, view models e resultados validados.
- Os controllers retornam páginas Razor. Não existem endpoints JSON públicos nem um frontend separado consumindo a aplicação.
- Erros de validação são convertidos em `AppValidationException` na Application e mapeados para `ModelState` na Web.

## 5. Modelo de dados

### 5.1 Entidades

**Note**

| Campo | Tipo | Regras |
|-------|------|--------|
| `Id` | `int` (identity) | Chave primária. |
| `Titulo` | `nvarchar(120)` | Opcional; exibido como "(Sem título)" quando vazio. |
| `Descricao` | `nvarchar(4000)` | Opcional. |
| `Prioridade` | `nvarchar(20)` | Enum convertido para texto; `Baixa`, `Media` ou `Alta`. |
| `DataEvento` | `date` | Opcional; dia do calendário local do evento. Nulo = nota sem evento. |
| `HoraEvento` | `time(0)` | Opcional; horário local do evento. Nulo com `DataEvento` preenchido = dia inteiro. |
| `AvisoMinutosAntes` | `int` | Opcional; nulo = sem notificação. Valores permitidos: 5, 15, 30, 60 ou 1440. Exige `DataEvento`. |
| `CriadoEm` | `datetime2` | UTC, automático. |
| `AtualizadoEm` | `datetime2` | UTC, automático a cada alteração. |
| `IsDeleted` | `bit` | `false` por padrão; filtro global de consulta. |

**Category**

| Campo | Tipo | Regras |
|-------|------|--------|
| `Id` | `int` (identity) | Chave primária. |
| `Titulo` | `nvarchar(60)` | Obrigatório, aparado, único ignorando caixa. |
| `CriadoEm` | `datetime2` | UTC, automático. |
| `AtualizadoEm` | `datetime2` | UTC, automático. |

**NoteChecklistItem**

| Campo | Tipo | Regras |
|-------|------|--------|
| `Id` | `int` (identity) | Chave primária. |
| `NoteId` | `int` | FK para `Note`, `ON DELETE CASCADE`. |
| `Texto` | `nvarchar(200)` | Obrigatório, aparado; itens em branco são descartados. |
| `Concluido` | `bit` | `false` por padrão. |
| `Ordem` | `int` | Ordem de exibição, atribuída pela posição no formulário. |

**NoteCategory** (tabela de vínculo)

| Campo | Tipo | Regras |
|-------|------|--------|
| `NoteId` | `int` | FK para `Note`, `ON DELETE CASCADE`. |
| `CategoryId` | `int` | FK para `Category`, `ON DELETE CASCADE`. |
| — | — | Chave primária composta (`NoteId`, `CategoryId`). |

### 5.2 Diagrama

```mermaid
erDiagram
    NOTE ||--o{ NOTE_CATEGORY : "possui"
    CATEGORY ||--o{ NOTE_CATEGORY : "classifica"
    NOTE ||--o{ NOTE_CHECKLIST_ITEM : "contém"

    NOTE {
        int Id PK
        string Titulo
        string Descricao
        string Prioridade
        date DataEvento
        time HoraEvento
        int AvisoMinutosAntes
        datetime CriadoEm
        datetime AtualizadoEm
        bool IsDeleted
    }

    CATEGORY {
        int Id PK
        string Titulo
        datetime CriadoEm
        datetime AtualizadoEm
    }

    NOTE_CHECKLIST_ITEM {
        int Id PK
        int NoteId FK
        string Texto
        bool Concluido
        int Ordem
    }

    NOTE_CATEGORY {
        int NoteId PK
        int CategoryId PK
    }
```

### 5.3 Índices

- `IX_Categories_Titulo` — único, aproveitando collation case-insensitive do SQL Server.
- `IX_Notes_IsDeleted_CriadoEm` — apoia a listagem padrão (ativas, mais recentes primeiro).
- `IX_Notes_IsDeleted_DataEvento` — apoia o filtro por período e a consulta mensal do calendário, ignorando notas sem evento.
- `IX_NoteCategories_CategoryId` — apoia o filtro por categoria.
- `IX_NoteChecklistItems_NoteId_Ordem` — apoia a leitura ordenada do checklist de cada nota.

### 5.4 Relacionamentos e cascata

- `Note` e `Category` têm relacionamento muitos-para-muitos via `NoteCategories`.
- `Note` e `NoteChecklistItem` têm relacionamento um-para-muitos via `NoteId`, com `ON DELETE CASCADE`.
- A chave primária composta impede vínculos duplicados.
- As duas FKs da tabela de vínculo usam `ON DELETE CASCADE`: excluir uma nota ou categoria remove apenas os vínculos correspondentes.
- A exclusão de nota é lógica (`IsDeleted`); por isso não há cascata física em `Notes` no fluxo normal. Itens de checklist seguem a nota e não são carregados para notas excluídas por filtro global.
- O filtro global de consulta esconde notas excluídas de listagens, filtros e edições.

## 6. Comportamentos técnicos

### 6.1 Soft delete de notas

- A exclusão executada pelo usuário grava `IsDeleted = true` e atualiza `AtualizadoEm`.
- Um filtro global de consulta (`HasQueryFilter`) garante que notas excluídas não apareçam em listagens, filtros ou carregamentos de edição.
- Não há tela de lixeira no MVP; a restauração pode ser adicionada futuramente sem migration estrutural.
- A exclusão de categoria não altera `IsDeleted` de nenhuma nota.

### 6.2 Filtro por categorias (OU)

- Sem categorias selecionadas, a consulta não aplica predicado de categoria e retorna todas as notas ativas.
- Com N categorias, a nota é retornada se tiver pelo menos uma delas.
- A consulta considera apenas notas ativas e inclui as categorias de cada nota para exibição.
- A ordem da lista é `CriadoEm` decrescente.

### 6.3 Unicidade de categoria

- O título é aparado antes de salvar.
- A validação na Application retorna mensagem amigável ("Já existe uma categoria com esse título").
- O índice único no banco é a garantia final; violações concorrentes devem ser convertidas em erro de validação amigável.
- A collation `CI` é fixada explicitamente nas colunas de texto (`SQL_Latin1_General_CP1_CI_AS`), para que a regra não dependa apenas da collation do servidor.

### 6.4 Exclusão de categoria

- A operação remove os vínculos e a categoria na mesma transação.
- O cascade das FKs de `NoteCategories` limpa os vínculos, inclusive de notas soft-deleted.
- As notas nunca são excluídas por consequência da exclusão de uma categoria.

### 6.5 Validação e mapeamento de erros

- Validadores ficam na Application e são executados pelos serviços de caso de uso.
- Regras previstas:
  - Nota: título até 120 caracteres; descrição até 4.000; prioridade deve ser um valor válido do enum; checklist com até 50 itens, cada um até 200 caracteres; horário de evento exige data de evento; antecedência de notificação exige evento e deve estar entre 5, 15, 30, 60 ou 1.440 minutos; filtro por data não aceita data inicial posterior à final.
  - Categoria: título obrigatório, até 60 caracteres, sem duplicidade case-insensitive.
- Falhas geram `AppValidationException`; a Web adiciona as mensagens ao `ModelState` e devolve o formulário preservando os dados digitados.
- O `asp-validation-summary` exibe erros que não correspondem a um campo específico, como categorias inexistentes.

### 6.6 Seed

- Executado apenas em Development e somente quando não há notas nem categorias cadastradas (idempotente).
- Categorias: Trabalho, Pessoal e Estudos.
- Notas: seis exemplos com descrições, cobrindo as três prioridades, notas sem categoria, com uma categoria e com múltiplas categorias — o suficiente para demonstrar o filtro OU.
- Nenhuma nota de exemplo possui checklist, evento ou notificação.
- O seed não cria notas excluídas nem altera dados de um banco já populado.

### 6.7 Datas e ordenação

- `CriadoEm` e `AtualizadoEm` são persistidos em UTC e convertidos para o fuso local apenas na exibição.
- `DataEvento` e `HoraEvento` representam data/horário de calendário local e não passam por conversão de fuso; são persistidos como `date` e `time(0)`.
- `AtualizadoEm` é renovado em edições, na exclusão lógica e em toggles de checklist.
- A lista de notas é ordenada por `CriadoEm` decrescente; o filtro por data não altera a ordenação.

### 6.8 Migrations e inicialização

- A migration `InitialCreate` cria `Notes`, `Categories`, `NoteCategories`, índices e FKs.
- A migration `AddNoteChecklistItems` cria `NoteChecklistItems` com FK em cascata e índice `(NoteId, Ordem)`, sem alterar colunas existentes de `Notes`.
- A migration `AddNoteEvent` (prevista para a Fase de features adicionais) adiciona as colunas opcionais `DataEvento`, `HoraEvento` e `AvisoMinutosAntes` em `Notes` e o índice `(IsDeleted, DataEvento)`; notas existentes permanecem sem evento e sem notificação.
- O `appsettings.json` do projeto Web traz a string padrão de LocalDB (sem segredo); na máquina de desenvolvimento, a string real do SQL Server 2022 em Docker é fornecida por user secrets (`ConnectionStrings:DefaultConnection`).
- Em Development, a aplicação aplica migrations pendentes e executa o seed na inicialização (`DatabaseInitializer`), antes de disponibilizar o pipeline.
- Em produção, migrations são aplicadas explicitamente pelo CD antes do deploy; o seed não roda. O pipeline é separado em dois workflows: o CI (`.github/workflows/ci.yml`) compila em Release e publica o artefato `.net-app` em `push`/`pull_request` para `main` (sem acessar a Azure nem segredos) e o CD (`.github/workflows/cd.yml`) só dispara quando o CI conclui com sucesso na branch principal, baixando o artefato dessa execução e usando o commit dela (`head_sha`) para aplicar as migrations com `dotnet ef database update` (ferramenta 10.0.16). Antes das migrations, o CD define os App Settings `ConnectionStrings__DefaultConnection` (a partir do secret `AZURESQL_CONNECTIONSTRING`, nunca versionado) e `ASPNETCORE_ENVIRONMENT=Production`; falha em qualquer etapa impede o deploy, sem `Down` automático.

### 6.9 Interface de notas (Fase 4)

- `NotesController` expõe listagem com filtro, criação, edição e exclusão. O controller depende de `INoteService` e `ICategoryService`, sem acessar `DbContext` ou entidades de domínio.
- View models dedicados (`NotesIndexViewModel`, `NoteFormViewModel`, `NoteListItemViewModel`, `NoteDeleteViewModel` e `CategoryOptionViewModel`) isolam a UI dos DTOs da Application.
- O filtro usa formulário GET com checkboxes `categoriaIds` e semântica OU. Sem seleção, todas as notas ativas são exibidas; "Limpar filtro" leva a `/Notes`.
- A listagem usa cards responsivos com título (ou "(Sem título)"), badge de prioridade, categorias e data de criação em hora local.
- Criação e edição redirecionam para a lista sem filtro após sucesso. Em erro de validação, o formulário é devolvido com os dados digitados e as categorias recarregadas.
- A exclusão exige confirmação e usa POST com token antifalsificação; nota inexistente ou já excluída responde com não encontrado.
- O link "Notas" entra na navegação principal nesta fase; o polimento de layout e navegação fica na Fase 5.

### 6.10 Experiência de notas, checklist e tema (Fase 5)

- A rota padrão é `{controller=Notes}/{action=Index}/{id?}`; a marca e o primeiro item da navegação apontam para Notas. `Home/Index` redireciona para `/Notes` e `Home/Error` permanece.
- A listagem renderiza post-its responsivos com título (ou "(Sem título)"), descrição com quebras de linha preservadas e sem truncamento, prioridade, categorias, data local e ações com ícones.
- Cores dos post-its por prioridade: Baixa = verde-menta, Média = amarelo, Alta = coral; variáveis CSS próprias garantem contraste nos temas claro e escuro.
- Os ícones das ações vêm de um sprite SVG local (`_IconSprite.cshtml`) referenciado por `<use>`, com `currentColor` e rótulos acessíveis. Editar, excluir e alternar tema são botões somente de ícone com `aria-label` e `title`; no desktop com mouse, editar/excluir têm opacidade zero até hover ou `focus-within` do post-it/linha, sem deslocar o layout. A regra só vale para `min-width: 768px` com `hover: hover` e `pointer: fine`, então telas pequenas e dispositivos sem hover mantêm as ações sempre visíveis.
- O filtro de categorias é um painel compacto com formulário GET e checkboxes `categoriaIds` (semântica OU). As opções são chips: ao marcar, o chip muda de cor, exibe marca de seleção e é fixado antes das demais. A busca em `site.js` filtra apenas categorias não selecionadas, ignorando caixa e acentos, e mostra aviso quando não há correspondência; categorias selecionadas permanecem visíveis e a seleção continua na URL. Na página de notas, o painel de filtros é uma barra horizontal única e justificada no topo do container: título de categorias, busca, chips, botão-ícone de calendário e ação Limpar filtro na mesma linha (com quebra natural em telas estreitas), sem textos de ajuda (descrições) no painel. O servidor ordena as categorias com as selecionadas primeiro e as demais mais recentes primeiro (`CriadoEm` desc); o `site.js` oculta por largura (`is-capped`) as não selecionadas que não cabem, revelando-as quando a busca casa com o título. Com JavaScript, o botão Filtrar é ocultado e cada clique em categoria — ou o Aplicar do mini-calendário — envia o formulário GET automaticamente, preservando o texto de busca em `sessionStorage` para restauração após o envio.
- O checklist é opcional e modelado por `NoteChecklistItem`; a existência de itens define se a nota possui checklist. `UsarChecklist` é apenas um controle de UI.
- No formulário, ativar o checklist exibe o editor com inclusão, remoção, edição de itens e estado de conclusão; desativar avisa que os itens serão removidos ao salvar. O JavaScript de `site.js` reindexa as linhas; itens existentes continuam editáveis sem JavaScript.
- Na edição, os itens são sincronizados por `Id`: itens existentes são atualizados, linhas novas (`Id = 0`) são criadas e itens ausentes são removidos. Itens em branco são descartados e a ordem segue a posição no formulário.
- O percentual é calculado no servidor com arredondamento (`Round(100 × concluídos / total)`); sem itens, o post-it não exibe percentual nem barra.
- Cada item do post-it é um formulário POST com token antifalsificação que alterna `Concluido`, renova `AtualizadoEm` e preserva os `categoriaIds` do filtro no redirecionamento. Nota ou item inexistente excluído responde `404`.
- O tema usa `data-bs-theme` do Bootstrap 5.3.3 aplicado por script inline no `<head>` antes do CSS, evitando flash. O padrão é Sistema; o botão da navbar alterna `Sistema → Claro → Escuro` com persistência em `localStorage`. Mudanças de `prefers-color-scheme` são acompanhadas em tempo real no modo Sistema; sem armazenamento disponível, o fallback é o tema do sistema. O atributo `data-theme-preference` no `<html>` controla por CSS qual dos ícones do botão (Sistema, Claro ou Escuro) é exibido, sem piscar vários ícones no carregamento. Os ícones dos botões de tema e de notificações da navbar são ampliados para 1,25em por seletores de ID (`#theme-toggle .icon` e `#notification-toggle .icon`), sem alterar a regra global `.icon` (1em) nem os botões `.btn-icon` dos post-its.

### 6.11 Agenda, calendário e notificações (Fase de features adicionais)

- **Modelo do evento:** `DataEvento` (`DateOnly?`) e `HoraEvento` (`TimeOnly?`) representam data/horário local de calendário; `HoraEvento` nulo com `DataEvento` preenchido indica dia inteiro. `AvisoMinutosAntes` (`int?`) aceita 5, 15, 30, 60 ou 1.440; é limpo quando a data do evento é removida.
- **Formulário:** a seção "Evento" tem data, horário opcional e select de antecedência. Sem data, horário e antecedência são desabilitados/limpos; sem horário, o formulário informa que o evento é de dia inteiro. Erros de validação preservam os valores digitados.
- **Post-it:** quando há evento, exibe data e horário (ou "Dia inteiro") com ícone de calendário; notas sem evento permanecem como hoje.
- **Filtro por data:** na interface, um botão apenas com ícone de calendário na linha do filtro de categorias abre um mini-calendário compacto para selecionar início e fim em um único calendário (inputs ocultos `dataInicio`/`dataFim`, intervalo destacado e botões Limpar/Aplicar); a listagem aceita `dataInicio` e `dataFim` inclusivos. Um único limite funciona como período aberto; limites iguais representam um dia específico; limites invertidos geram erro de validação. O filtro de categorias continua em OU e o período entra em E; a URL preserva ambos e o redirect do toggle de checklist repete `dataInicio`/`dataFim`. "Limpar filtro" remove categorias e datas. Com JavaScript, Aplicar no mini-calendário envia o formulário automaticamente (sem botão Filtrar). O botão-ícone do calendário usa altura mínima equivalente à dos botões `.btn-sm` com texto e oculta o rótulo vazio (`.periodo-label:empty`) para o ícone ficar centralizado quando não há período selecionado.
- **Calendário mensal:** `CalendarController.Index(int? ano, int? mes)` renderiza uma grade server-rendered começando na segunda-feira, com navegação para mês anterior, próximo e atual. As notas ativas com evento no mês são agrupadas por `DataEvento` e exibidas em cada dia com horário (ou "Dia inteiro"), título com fallback "(Sem título)" e indicador de prioridade. Dias sem notas continuam clicáveis. Clicar no dia abre `/Notes?dataInicio=AAAA-MM-DD&dataFim=AAAA-MM-DD`; clicar em uma nota abre sua edição.
- **Navegação:** o item "Calendário" entra na navbar com ícone próprio, entre Notas e Categorias. Meses são alterados por links GET, sem JavaScript obrigatório; o mês atual é o padrão quando `ano`/`mes` não são informados.
- **Notificações enquanto a aplicação está aberta:** um `ViewComponent` no layout renderiza em JSON (script `application/json`, não endpoint público) as notas com evento e antecedência que ainda podem gerar aviso. O botão de sino na navbar solicita permissão do navegador, persiste a preferência em `localStorage` e informa os estados não suportado/negado.
- **Agendamento no cliente:** `site.js` verifica os avisos pendentes ao carregar e em intervalo curto. O horário do aviso é `DataEvento + (HoraEvento ?? 09:00) - AvisoMinutosAntes`, no fuso local do navegador. O mesmo aviso é identificado por nota, data, horário e antecedência e registrado em `localStorage` para não repetir; editar qualquer um desses campos gera nova chave e reagenda.
- **Fallback e histórico:** se a permissão do navegador não estiver disponível ou tiver sido negada, o aviso aparece como alerta fixo na página, no canto inferior esquerdo (`position: fixed`), com `role="alert"` e botão de dispensar. Avisos vencidos há mais de 24 horas não são exibidos retroativamente. Clicar na notificação do navegador foca a janela e abre a nota ou a listagem filtrada do dia.
- **Fora do escopo:** Web Push com aba fechada, service worker, recorrência, múltiplos eventos por nota, fuso por evento, calendários externos e envio de e-mail/SMS.

## 7. Riscos e pontos de atenção técnicos

| Ponto | Risco | Recomendação |
|-------|-------|--------------|
| Sem testes automatizados | Regressões silenciosas em filtro, unicidade e soft delete | Cumprir o checklist manual e criar projeto xUnit no próximo ciclo. |
| Sem busca nem paginação | Lista degrada com muitas notas | Monitorar volume; busca e paginação são candidatos ao próximo ciclo. |
| Sem autenticação | Qualquer pessoa com acesso ao app vê todas as notas | Executar localmente ou em rede privada; autenticação exigirá `UserId` no modelo. |
| Soft delete sem lixeira | Usuário não consegue desfazer sozinho uma exclusão | Documentar o comportamento; tela de restauração no roadmap. |
| Unicidade depende de collation | Ambiente com collation case-sensitive permitiria duplicatas | Collation `CI` fixada explicitamente nas colunas de texto; validar manualmente a unicidade case-insensitive. |
| Concorrência na unicidade | Duas gravações simultâneas podem violar o índice único | Capturar a violação e devolver erro de validação amigável. |
| Seed em produção | Dados de exemplo indesejados | Restringir o seed ao ambiente Development. |
| Migration automática no startup | Falha de conexão impede a aplicação de subir em Development | Garantir SQL Server disponível e manter a migração explícita em produção. |
| Runner do CD sem acesso ao Azure SQL | A migração falha antes do deploy e a nova versão não é publicada | Validar a conectividade do runner com o `notekeeper-sql-prod` na primeira execução; se o firewall bloquear, ajustar as regras do SQL Server antes de publicar (a guarda do CD já impede deploy sem migração). |
| CD disparar sem CI verde | Publicação de código não validado em produção | O CD depende de `workflow_run` do CI com guarda de conclusão `success` e evento `push`/`workflow_dispatch`; CI de pull request, falha ou cancelamento não publicam. |
| Campos da nota opcionais | Lista com itens sem identificação | Fallback "(Sem título)"; reavaliar a obrigatoriedade após uso real. |
| Container Docker sem volume | Dados são perdidos se o container for recriado | O ambiente de desenvolvimento usa o container `notekeeper-sql` com o volume nomeado `notekeeper-sql-data`. |
| Filtro não preservado após salvar ou excluir | O usuário precisa reaplicar a seleção | Comportamento aceito no MVP; o toggle de checklist preserva o filtro atual. |
| Desativar checklist remove itens | Perda de itens sem confirmação | Aviso visível no formulário ao desativar; o usuário decide antes de salvar. |
| Toggle de checklist com recarga | Página recarrega ao marcar/desmarcar item | Aceito no MVP para manter HTML server-rendered e fonte da verdade no servidor; filtro preservado. |
| Linhas dinâmicas de checklist | Nomes de campos desatualizados após remover/adicionar | Reindexação em `site.js`; validar adicionar, remover e erro de validação. |
| Flash de tema no carregamento | Interface pisca no tema oposto | Script inline no `<head>` antes do CSS. |
| `localStorage` indisponível | Preferência manual não persiste | Fallback para o tema do sistema. |
| Contraste no tema escuro | Cores fixas deixam componentes ilegíveis | Usar variáveis do Bootstrap e variáveis próprias dos post-its; validar visualmente nos dois temas. |
| Notificação só com a aplicação aberta | Aba fechada ou suspensa não gera aviso | Documentar o comportamento; Web Push fica no roadmap futuro. |
| Permissão de notificação negada ou indisponível | Usuário não recebe notificação do navegador | Fallback de alerta na página e estado visível no botão de notificações. |
| Deduplicação em `localStorage` | Limpar o armazenamento ou trocar de navegador pode repetir avisos | Aceito no MVP local; chave inclui nota, data, horário e antecedência. |
| Evento de dia inteiro sem hora | Referência de horário precisa ser previsível | Adotar 09:00 locais como referência do aviso e exibir essa regra no formulário. |
| Data/horário local do evento | Fuso diferente do local de cadastro não é suportado | Documentar que o evento pertence ao calendário local do usuário único. |
| Grade mensal em telas pequenas | Células ficam apertadas com muitas notas | Layout compacto com rolagem/empilhamento e truncamento visual apenas no calendário, mantendo o título completo na listagem. |
| ViewComponent de lembretes em todas as páginas | Consulta adicional por requisição | Consultar apenas notas ativas com `DataEvento` e `AvisoMinutosAntes` preenchidos, apoiada pelo índice `(IsDeleted, DataEvento)`. |

## 8. Roadmap de implementação em fases

### 8.1 Princípios da sequência

- Dependências apontam para dentro: domínio antes de aplicação, aplicação antes de infraestrutura, infraestrutura antes da interface.
- Categorias vêm antes de notas, porque as notas dependem de categorias para o relacionamento e o filtro.
- Cada fase termina com build limpo e, quando possível, verificação manual do fluxo entregue.
- Não criar API, SPA ou projeto de frontend separado em nenhuma fase.
- Testes automatizados ficam para o ciclo pós-MVP; até lá, vale o checklist manual.

### 8.2 Visão geral

| Fase | Foco | Depende de |
|------|------|------------|
| 0 | Preparação da solução e dependências | — |
| 1 | Fundação de domínio e banco | 0 |
| 2 | Categorias ponta a ponta | 1 |
| 3 | Notas: núcleo e persistência | 2 |
| 4 | Notas: interface e filtro | 3 |
| 5 | Seed, integração e polimento | 4 |
| Adicional | Agenda, calendário e notificações | 5 |
| 6 | Homologação e aceite (adiada) | Fase adicional |
| 7 | Evolução pós-MVP (adiada) | 6 |

### 8.3 Fase 0 — Preparação da solução

**Objetivo:** criar a base versionada, com projetos, referências e pacotes corretos.

**Entregáveis:**
- Solução `NoteKeeper.slnx`.
- Quatro projetos em `src/`: `NoteKeeper.Domain`, `NoteKeeper.Application`, `NoteKeeper.Infrastructure` e `NoteKeeper.Web`.
- Referências: Application → Domain; Infrastructure → Application e Domain; Web → Application e Infrastructure.
- Pacotes: FluentValidation na Application; EF Core SqlServer e Design na Infrastructure; Design na Web.
- Connection string de desenvolvimento (SQL Server em Docker via user secrets; LocalDB como padrão no `appsettings.json`) e `.gitignore` conferido.

**Critério de conclusão:** `dotnet build` da solução passa, sem API e sem projeto de frontend separado.

**Dependência:** nenhuma.

### 8.4 Fase 1 — Fundação de domínio e banco

**Status:** concluída em 10/12/2026.

**Objetivo:** modelar o domínio e criar o schema inicial.

**Entregáveis:**
- Entidades `Note` e `Category`, enum `NotePriority`.
- `NoteKeeperDbContext` e configurações de entidade (tamanhos, enum como texto, filtro global, índices e tabela de vínculo).
- Migration `InitialCreate`.
- Banco SQL Server configurado.

**Critério de conclusão:** a migration cria `Notes`, `Categories` e `NoteCategories` com chaves, índices e FKs esperados; o banco é atualizado sem erros.

**Dependência:** Fase 0.

### 8.5 Fase 2 — Categorias ponta a ponta

**Status:** concluída em 10/12/2026.

**Objetivo:** entregar o primeiro fluxo completo e validar a arquitetura em uma fatia vertical.

**Entregáveis:**
- `ICategoryRepository`, DTOs, `CategoryInput`, validador FluentValidation e `CategoryService`.
- `CategoryRepository` com verificação de título único.
- `CategoriesController` e views de listagem, criação, edição e exclusão.
- Confirmação de exclusão e mensagens de sucesso/erro.

**Critério de conclusão:** é possível criar, renomear, listar e excluir categorias; duplicatas são rejeitadas com mensagem clara. A preservação de notas ao excluir categoria será revalidada após a Fase 4.

**Dependência:** Fase 1.

### 8.6 Fase 3 — Notas: núcleo e persistência

**Status:** concluída em 14/12/2026.

**Objetivo:** implementar as regras de notas, o relacionamento com categorias e a consulta de filtro.

**Entregáveis:**
- `INoteRepository`, `NoteDto`, `NoteInput`, validador FluentValidation e `NoteService`.
- `NoteRepository` com inclusão de categorias, filtro OU, ordenação e soft delete.
- Sincronização de categorias na criação/edição e validação de categorias inexistentes.
- Registro dos repositórios e serviços na DI.

**Critério de conclusão:** build limpo e revisão das regras de criação, edição, exclusão lógica e filtro; a validação funcional ocorre na Fase 4.

**Dependência:** Fase 2.

### 8.7 Fase 4 — Notas: interface e filtro

**Status:** concluída em 14/12/2026.

**Objetivo:** expor o fluxo de notas na interface MVC.

**Entregáveis:**
- `NotesController`, view models e views de listagem, criação e edição.
- Formulário com prioridade e seleção múltipla de categorias.
- Filtro por categoria com semântica OU e comando para limpar.
- Exibição de prioridade, categorias, data e estado vazio.
- Confirmação de exclusão e mensagens de feedback.

**Decisões de interface confirmadas:**
- Filtro por checkboxes com envio GET, sem JavaScript; a seleção fica na URL.
- Redirecionamento para a lista sem filtro após criar, editar ou excluir.
- Listagem em cards responsivos, com badges de prioridade e categorias.
- Link "Notas" na navegação principal já nesta fase; o polimento de layout fica na Fase 5.
- Nenhuma alteração em `Application`, `Infrastructure`, schema, migrations, seed ou DI.

**Critério de conclusão:** os cenários de notas do checklist manual passam, incluindo filtro OU, limpeza do filtro, edição de vínculos e exclusão lógica.

**Validação manual realizada:** criação com e sem categorias, edição com preservação de vínculos e atualização de `AtualizadoEm`, exclusão lógica com retorno 404 para edição posterior, filtro por uma e duas categorias (OU), limpeza do filtro, estados vazios, fallback "(Sem título)", mensagens de validação, preservação dos dados digitados, recarga de categorias e rejeição de POST sem token antifalsificação. As páginas respondem como HTML server-rendered e não há endpoints JSON de API. A responsividade foi conferida pela grade e pelos utilitários Bootstrap (`col-12`, `col-md-6`, `col-xl-4`, `flex-wrap`).

**Dependência:** Fase 3.

### 8.8 Fase 5 — Seed, integração e polimento

**Status:** concluída em 14/12/2026.

**Objetivo:** integrar os fluxos, preparar a demonstração e ajustar a experiência.

**Entregáveis:**
- Seeder idempotente com categorias e notas simples de exemplo, sem checklists, restrito a Development.
- Aplicação de migrations e seed na inicialização em Development.
- Abertura direta na seção de notas, navegação entre notas e categorias, layout, estados vazios e responsividade.
- Post-its com descrição e cores por prioridade.
- Checklist opcional com percentual, toggle no post-it e editor no formulário.
- Tema automático pelo sistema e alternância manual persistente.
- Revisão de textos e mensagens em PT-BR.

**Decisões de experiência confirmadas:**
- Checklist opcional ativado pelo usuário; notas simples continuam possíveis sem checklist.
- Toggle no post-it e edição no formulário (adicionar, remover, editar e marcar itens).
- Tema automático com botão manual em três estados (`Sistema → Claro → Escuro`).
- Seed sem checklists; categorias e notas simples para demonstrar filtro e post-its.
- Sem API, SPA, frontend separado ou testes automatizados nesta fase.

**Critério de conclusão:** a aplicação sobe em banco vazio com dados de exemplo; reiniciar não duplica o seed; a jornada completa funciona.

**Dependência:** Fase 4.

### 8.9 Fase de features adicionais — Agenda, calendário e notificações

**Status:** implementada em 14/12/2026 e validada manualmente (build limpo; checklist de evento, filtro por data, calendário e notificações executado via HTTP e navegador).

**Objetivo:** agregar agenda às notas, com data/horário de evento, filtro por data, calendário mensal e notificações no navegador enquanto a aplicação estiver aberta.

**Entregáveis:**
- Campos `DataEvento`, `HoraEvento` e `AvisoMinutosAntes` em `Note`, configuração EF e migration `AddNoteEvent` com índice `(IsDeleted, DataEvento)`.
- DTO/input/validações e mapeamento dos campos de evento e antecedência; consulta de notas por período e por mês.
- Formulário com seção "Evento" (data, horário opcional e antecedência), exibição do evento nos post-its e preservação dos dados em erro de validação.
- Filtro de notas por dia específico ou período inclusivo, combinado com categorias e preservado na URL e no toggle de checklist.
- Aba superior **Calendário** com grade mensal a partir de segunda-feira, navegação entre meses e clique no dia abrindo Notas filtradas.
- Botão de notificações na navbar, permissão do navegador, agendador em `site.js`, deduplicação em `localStorage`, aviso visual na página como fallback e abertura da nota ao clicar na notificação.
- Atualização de PRD, TDD, README, specs OpenSpec e checklist manual.

**Decisões confirmadas:**
- Nome: Fase de features adicionais; Fases 6 e 7 adiadas.
- Evento com data opcional e horário opcional; sem horário = dia inteiro; evento único, sem recorrência.
- Filtro por dia único e intervalo inclusivo, combinado com categorias (OU) em E com a data.
- Clique no dia do calendário abre a listagem de notas filtrada por aquele dia; semana começa na segunda-feira.
- Notificações no navegador enquanto a aplicação estiver aberta, com fallback na página; sem Web Push nesta fase.
- Antecedência por nota com opções fixas: sem notificação, 5, 15, 30 min, 1 h ou 1 dia.
- Eventos de dia inteiro usam 09:00 locais como referência do aviso.

**Critério de conclusão:** build limpo, migration aplicada em Development, cenários de evento, filtro por data, calendário e notificação validados manualmente, sem API pública, SPA ou testes automatizados nesta fase.

**Dependência:** Fase 5.

### 8.10 Fase 6 — Homologação e aceite (adiada)

**Status:** adiada até a conclusão da Fase de features adicionais.

**Objetivo:** validar o MVP contra os critérios de produto e técnicos.

**Entregáveis:**
- Execução completa do checklist manual.
- Correção de defeitos encontrados.
- Verificação dos critérios de aceite de produto e dos critérios técnicos de pronto.
- Atualização dos documentos se alguma decisão mudar.

**Critério de conclusão:** todos os critérios de aceite estão marcados e não há defeito bloqueante conhecido.

**Dependência:** Fase de features adicionais.

### 8.11 Fase 7 — Evolução pós-MVP (adiada)

**Status:** adiada após a Fase 6.

**Objetivo:** reduzir dívida técnica e evoluir o produto em incrementos independentes.

**Ordem sugerida:**
1. Testes automatizados (xUnit) para filtro, unicidade, soft delete e validações.
2. Busca textual por título e descrição.
3. Paginação da lista.
4. Ordenação por prioridade.
5. Autenticação multiusuário com `UserId`.
6. Lixeira e restauração de notas.

**Critério de conclusão:** cada item entra como incremento separado, com testes antes de refatorações estruturais.

**Dependência:** Fase 6.

## 9. Critérios técnicos de pronto

- [ ] Solução com quatro projetos e dependências apontando para dentro.
- [ ] `dotnet build` sem erros.
- [ ] Migration cria tabelas, índices e FKs esperados.
- [ ] Nenhuma API pública exposta; rotas servem apenas as páginas da aplicação.
- [ ] Interface server-rendered com Razor Views, sem SPA ou projeto separado.
- [ ] Views, CSS e JavaScript entregues pelo próprio `NoteKeeper.Web`.
- [ ] Soft delete oculta notas excluídas de listagens, filtros e edições.
- [ ] Unicidade de categoria garantida na Application e no banco.
- [ ] Validações retornam mensagens no formulário sem perder os dados digitados.
- [ ] Seed idempotente e restrito a Development.
- [ ] Migration de checklist cria tabela, FK em cascata e índice sem alterar `Notes`.
- [ ] Checklist opcional com percentual e toggle em POST antifalsificado.
- [ ] Post-its com descrição e cores por prioridade legíveis nos dois temas.
- [ ] Tema automático pelo sistema com alternância manual persistente.
- [ ] Evento opcional com data/horário local, dia inteiro e antecedência válida, sem recorrência.
- [ ] Filtro por data única ou intervalo, combinado com categorias e preservado na URL e no toggle.
- [ ] Calendário mensal server-rendered, começando na segunda-feira, com clique no dia abrindo Notas filtradas.
- [ ] Notificação no navegador com a aplicação aberta, sem duplicidade, e fallback visual na página.
- [ ] Connection string local sem segredos versionados.
- [ ] Checklist manual concluído.

## 10. Checklist de validação manual

Como esta entrega não terá testes automatizados, executar antes de considerar o MVP concluído:

1. Criar nota sem categoria e confirmar que aparece na lista e no filtro "todas".
2. Criar nota com duas categorias e confirmar as duas etiquetas na lista.
3. Filtrar por uma categoria e conferir que notas sem ela não aparecem.
4. Filtrar por duas categorias e confirmar a semântica OU (notas com apenas uma delas aparecem).
5. Limpar o filtro e confirmar o retorno de todas as notas ativas.
6. Editar uma nota e verificar que `AtualizadoEm` mudou e que o vínculo de categorias foi preservado.
7. Excluir uma nota e confirmar que ela some da lista e do filtro.
8. Criar categoria "Trabalho" e tentar "trabalho"/" TRABALHO "; ambas devem ser rejeitadas.
9. Renomear categoria e confirmar que as notas vinculadas continuam associadas.
10. Excluir categoria em uso e confirmar que as notas permanecem, sem a categoria.
11. Reiniciar a aplicação e confirmar que o seed não duplica dados.
12. Criar nota com título em branco e confirmar a exibição "(Sem título)".
13. Acessar a edição de uma nota excluída pela URL e confirmar que o registro não é encontrado.
14. Confirmar que as respostas são páginas HTML server-rendered e que não há endpoints JSON de API.
15. Navegar pelas telas de notas e categorias em uma janela pequena.
16. Acessar `/` e a marca NoteKeeper e confirmar que a seção de notas abre diretamente; conferir a navegação com Notas e Categorias e a ausência de Início.
17. Confirmar que cada nota aparece como post-it com descrição (preservando quebras de linha, sem truncar) e cor por prioridade: verde-menta (Baixa), amarelo (Média) e coral (Alta).
18. Criar nota sem checklist e confirmar que não exibe percentual nem barra de progresso.
19. Criar nota com checklist, adicionar/remover/editar itens e confirmar que a ordem é preservada e o percentual corresponde aos itens marcados.
20. Marcar e desmarcar itens diretamente no post-it, com filtro de categorias aplicado, e confirmar que o estado, o percentual, `AtualizadoEm` e o filtro são preservados.
21. Desativar o checklist de uma nota com itens, confirmar o aviso de remoção e que salvar remove os itens.
22. Enviar item com mais de 200 caracteres e mais de 50 itens e confirmar mensagem de validação sem perda dos dados digitados.
23. Confirmar que a requisição de toggle sem token antifalsificação é rejeitada e que toggle em nota excluída responde `404`.
24. Confirmar que o tema segue o sistema por padrão, que o botão alterna `Sistema → Claro → Escuro` e mantém a escolha após recarregar/navegar, e que a interface acompanha mudanças de `prefers-color-scheme` no modo Sistema.
25. Revisar contraste e legibilidade de notas, post-its, categorias, formulários, alertas e estados vazios nos temas claro e escuro.
26. Em banco vazio e Development, confirmar que a aplicação aplica migrations e cria as categorias e notas de exemplo sem checklists; reiniciar e confirmar que não há duplicatas. Confirmar que, com banco já populado, o seed não altera dados e que fora de Development não roda.
27. Criar nota apenas com data de evento, sem horário, e confirmar que ela é exibida como dia inteiro na listagem e no calendário.
28. Criar nota com data e horário, editar o evento e confirmar que o post-it, o calendário e o aviso refletem os novos valores.
29. Tentar salvar horário sem data, antecedência sem evento e data inicial posterior à final; confirmar mensagens e preservação dos dados digitados.
30. Filtrar por um dia específico, por um intervalo e combinando com categorias; confirmar a semântica OU das categorias, E com a data, e a URL com os parâmetros.
31. Alternar um item de checklist com filtro de categoria e data aplicados; confirmar que ambos continuam aplicados após o redirect.
32. Limpar o filtro e confirmar que categorias e datas são removidas e a lista completa volta.
33. Abrir a aba Calendário, navegar entre meses, confirmar a semana começando na segunda-feira, notas nos dias corretos e ausência de notas sem evento ou excluídas; clicar em um dia e confirmar a listagem filtrada.
34. Com a permissão de notificação concedida, configurar uma antecedência e confirmar um único aviso do navegador; recarregar/aguardar e confirmar que o mesmo aviso não se repete.
35. Negar ou remover a permissão de notificação e confirmar o aviso visual na página, com possibilidade de dispensar.
36. Alterar data, horário ou antecedência de uma nota e confirmar que o aviso é reagendado; remover a data e confirmar que não há novo aviso.
37. Confirmar que eventos de dia inteiro usam 09:00 locais como referência do aviso e que avisos vencidos há mais de 24 horas não aparecem retroativamente.
38. Validar o calendário, o filtro de datas e os avisos nos temas claro e escuro e em janelas pequenas.

## 11. Próximo passo

Fases 0 a 5 concluídas com build limpo, migration de checklist aplicada, seed idempotente, startup automático em Development, post-its, checklist opcional, tema automático/manual e documentação atualizada. A **Fase de features adicionais** foi implementada e validada manualmente. Próximo passo quando retomado: Fase 6 — Homologação e aceite; a Fase 7 permanece adiada após ela.
