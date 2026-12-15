# NoteKeeper — Planejamento de Produto

**Status:** MVP definido — Fases 0–5 concluídas; Fase de features adicionais (Agenda, calendário e notificações) implementada e validada manualmente; Fases 6 e 7 adiadas
**Última atualização:** 14/12/2026
**Documento técnico:** [tdd.md](./tdd.md) — decisões de arquitetura, modelo de dados, comportamentos, critérios técnicos e roadmap de implementação.
**Fase 5:** seed idempotente, inicialização automática em Development, abertura direta em notas, post-its com descrição, checklist opcional com percentual e tema automático/manual implementados e validados manualmente.
**Fase de features adicionais:** agenda com data/horário opcional do evento (incluindo dia inteiro), filtro de notas por dia ou período, aba Calendário mensal e notificações no navegador com antecedência configurável por nota. As Fases 6 (homologação e aceite) e 7 (evolução pós-MVP) ficam adiadas até a conclusão dessa fase.

---

## 1. Visão

NoteKeeper é uma aplicação web pessoal para registrar notas rápidas com prioridade e organizá-las em categorias reutilizáveis. O valor está em encontrar rapidamente o que importa: a lista de notas pode ser filtrada por uma ou várias categorias e por data de evento, cada nota exibe sua prioridade — Baixa, Média ou Alta — e notas com evento aparecem em um calendário mensal e podem gerar notificações no navegador.

## 2. Problema e proposta

Ideias, tarefas e lembretes se acumulam em lugares diferentes e perdem contexto. O NoteKeeper centraliza esse conteúdo em notas simples, com dois eixos de organização:

- **Prioridade**, para saber o que atacar primeiro.
- **Categorias**, para agrupar assuntos e filtrar a lista.
- **Agenda**, para associar um dia e horário opcional a uma nota, visualizar os eventos no calendário e receber lembretes no navegador.

Proposta do MVP: CRUD de notas e categorias, relacionamento muitos-para-muitos entre elas, filtro de notas por categoria e, na fase adicional, agenda com calendário e notificações.

## 3. Público, contexto e premissas

### 3.1 Público

- Usuário único, dono da instalação, **sem login**.
- Uso pessoal/local, com acesso à aplicação pela máquina do usuário ou rede confiável.

### 3.2 Premissas

- Volume esperado: dezenas a poucas centenas de notas — por isso a lista do MVP não terá paginação nem busca textual.
- Interface em português do Brasil.
- Aplicação web **server-rendered**, sem SPA e sem API pública.
- Categorias são globais para a instalação (não há escopo por usuário).
- Título de categoria é obrigatório: uma categoria sem título não teria como ser identificada no filtro. Essa regra é derivada do enunciado, não da entrevista.
- Prioridade sempre possui valor; quando não informada, assume **Média**.

### 3.3 Fora do escopo

- Autenticação, cadastro e permissões.
- Compartilhamento de notas entre pessoas.
- Busca textual, ordenação configurável e paginação.
- Anexos, rich text e etiquetas além das categorias.
- Reordenação por arrastar e soltar de post-its ou de itens de checklist.
- API pública ou endpoints REST para consumo externo.
- SPA, projeto de frontend separado, aplicativo mobile e integração com calendários externos (Google Agenda, Outlook, ICS).
- Eventos recorrentes, múltiplos eventos por nota e fuso horário por evento.
- Notificações em segundo plano com a aba ou o navegador fechados (Web Push) e envio de e-mail/SMS.
- Tela de lixeira/restauração de notas excluídas (não há restauração pela interface no MVP).

## 4. Escopo do MVP

### 4.1 Incluído

- CRUD completo de notas (criar, listar, editar e excluir com confirmação).
- CRUD completo de categorias (criar, listar, editar e excluir com confirmação).
- Associação de **zero ou várias** categorias por nota.
- Filtro da lista de notas por uma ou várias categorias, com semântica **OU**.
- Prioridade em três níveis: Baixa, Média e Alta.
- Abertura padrão diretamente na seção de notas.
- Notas exibidas como post-its responsivos com descrição visível e cor por prioridade.
- Checklist opcional por nota, com itens ordenados, conclusão e percentual.
- Tema claro/escuro automático conforme o sistema, com alternância manual em três estados.
- Dados de exemplo na primeira execução para demonstrar o filtro.
- Interface em português do Brasil, responsiva e navegável em telas pequenas.
- Data e horário opcionais de evento por nota, com suporte a evento de dia inteiro e um único evento por nota.
- Filtro de notas por data específica ou intervalo inclusivo, combinável com o filtro de categorias.
- Aba superior **Calendário** com visão mensal geral das notas agendadas, começando na segunda-feira.
- Notificação no navegador com antecedência configurável por nota, enquanto a aplicação estiver aberta, com aviso visual na página como alternativa.

### 4.2 Jornada principal

1. O usuário abre o NoteKeeper e cai diretamente na lista de notas, exibidas como post-its com prioridade, descrição, categorias e data.
2. Marca uma ou mais categorias no filtro e a lista passa a mostrar notas que tenham **qualquer** uma delas.
3. Cria uma nota informando título, descrição, prioridade e categorias (opcionais), ativando ou não um checklist.
4. Em uma nota com checklist, marca e desmarca itens diretamente no post-it e acompanha o percentual de conclusão.
5. Edita a nota para ajustar conteúdo, categorias ou itens do checklist.
6. Exclui uma nota após confirmação; ela deixa de aparecer na lista.
7. Gerencia categorias: cria, renomeia e exclui — ao excluir, as notas continuam existindo sem aquela categoria.
8. Altera o tema manualmente entre Sistema, Claro e Escuro, ou mantém o acompanhamento automático do sistema.
9. Agenda um evento em uma nota informando data e, opcionalmente, horário; sem horário, o evento fica marcado como dia inteiro.
10. Filtra as notas por uma data específica ou por um período e, se quiser, combina com as categorias selecionadas; também pode abrir a aba Calendário e clicar em um dia para ver as notas daquela data.
11. Escolhe, por nota com evento, se deseja ser notificado e com quanta antecedência; ao ativar as notificações no navegador, recebe o aviso enquanto a aplicação estiver aberta.

## 5. Requisitos funcionais

| ID | Requisito | Critério de aceite |
|----|-----------|--------------------|
| RF01 | Criar nota | O formulário aceita título, descrição, prioridade, zero ou mais categorias e, opcionalmente, data/horário de evento e antecedência de notificação; ao salvar, a nota aparece na listagem. |
| RF02 | Editar nota | O formulário carrega os valores atuais, incluindo categorias, evento e antecedência de notificação; ao salvar, a listagem reflete a alteração e a data de atualização é renovada. |
| RF03 | Excluir nota | A exclusão pede confirmação e a nota deixa de aparecer na listagem e em qualquer filtro; não há restauração pela interface no MVP. |
| RF04 | Listar notas | A lista mostra post-its com título, descrição, prioridade, categorias, data de criação e, quando houver, data/horário do evento; notas excluídas ficam ocultas. |
| RF05 | Gerenciar vínculos | Uma nota pode ter nenhuma, uma ou várias categorias; ao editar, o conjunto salvo é exatamente o marcado. |
| RF06 | Criar categoria | Título é obrigatório, normalizado (trim) e único sem diferenciar maiúsculas de minúsculas. |
| RF07 | Editar categoria | Permite renomear mantendo a regra de unicidade; as notas vinculadas continuam associadas. |
| RF08 | Excluir categoria | Pede confirmação, remove os vínculos e preserva todas as notas; a categoria deixa de aparecer no filtro. |
| RF09 | Filtrar notas | Ao marcar N categorias, a lista mostra notas que tenham **pelo menos uma** delas; sem seleção, mostra todas. |
| RF10 | Limpar filtro | Um comando limpa a seleção e restaura a lista completa. |
| RF11 | Dados de exemplo | Em banco vazio e em Development, a aplicação cria categorias e notas simples de exemplo, sem checklists. |
| RF12 | Checklist opcional | O formulário permite ativar um checklist, adicionar, editar e remover itens; a nota continua válida sem checklist. |
| RF13 | Progresso do checklist | O post-it exibe os itens com checkbox, a contagem de concluídos e o percentual de conclusão, sem barra quando não há checklist. |
| RF14 | Toggle no post-it | Marcar ou desmarcar um item no post-it grava o novo estado, renova a atualização da nota e preserva o filtro atual. |
| RF15 | Abertura em notas | A URL raiz e a marca abrem a seção de notas; a navegação principal mostra Notas, Calendário e Categorias. |
| RF16 | Tema automático e manual | A interface segue o tema do sistema e oferece um botão que alterna Sistema, Claro e Escuro com persistência no navegador. |
| RF17 | Busca no filtro de categorias | O filtro é compacto e dinâmico: permite buscar categorias por título sem diferenciar caixa ou acentos, mantém as selecionadas fixas e destacadas no início, exibe no espaço disponível apenas as selecionadas e as mais recentes — as demais aparecem ao pesquisar — e aplica o filtro automaticamente ao clicar em cada item (categoria ou período), preservando o texto buscado após o envio. |
| RF18 | Ações com ícones | Botões e ações principais exibem ícones; editar, excluir e tema usam somente ícone com nome acessível, e editar/excluir aparecem ao hover ou foco no desktop, permanecendo visíveis em telas pequenas e dispositivos sem hover. |
| RF19 | Evento na nota | O formulário permite informar uma data de evento e um horário opcional; sem horário, o evento é de dia inteiro. Cada nota tem no máximo um evento e não há recorrência. |
| RF20 | Filtrar notas por data | A listagem permite filtrar por um dia específico ou por um intervalo inclusivo de datas de evento, combinável com as categorias selecionadas; a seleção fica na URL e é preservada ao alternar itens de checklist. |
| RF21 | Calendário mensal | A navegação superior oferece a aba Calendário, com visão mensal começando na segunda-feira, navegação entre meses, destaque do mês atual e exibição das notas ativas nos dias agendados; clicar em um dia abre a listagem de notas filtrada por aquela data. |
| RF22 | Notificações de evento | Cada nota com evento pode escolher entre sem notificação, 5, 15, 30 minutos, 1 hora ou 1 dia de antecedência. Com a aplicação aberta, o sistema mostra notificação do navegador quando a permissão estiver concedida e um aviso na página como alternativa, sem repetir o mesmo aviso. |

## 6. Regras de negócio

| ID | Regra |
|----|-------|
| RN01 | A prioridade é sempre um dos valores `Baixa`, `Media` ou `Alta`; o padrão é `Media`. |
| RN02 | O título da categoria é obrigatório, tem no máximo 60 caracteres, é aparado e único ignorando caixa. |
| RN03 | Uma nota pode existir sem categoria alguma. |
| RN04 | Excluir uma categoria remove apenas os vínculos; as notas — inclusive as excluídas logicamente — permanecem no banco. |
| RN05 | Uma nota excluída deixa de aparecer em qualquer consulta; não há lixeira ou restauração pela interface no MVP. |
| RN06 | Título e descrição da nota são opcionais. Limites de implementação: título até 120 caracteres e descrição até 4.000. |
| RN07 | O filtro sem categorias selecionadas equivale a "todas as notas ativas". |
| RN08 | As datas de criação e atualização são exibidas em hora local. |
| RN09 | A ordem padrão da lista é a data de criação decrescente (mais recentes primeiro). |
| RN10 | No filtro com múltiplas categorias, vale a semântica **OU**: a nota aparece se tiver ao menos uma categoria selecionada. |
| RN11 | Nota sem título é exibida como "(Sem título)" na interface, para não gerar linhas em branco na lista. |
| RN12 | O checklist é opcional: a nota tem checklist quando possui pelo menos um item; desativá-lo e salvar remove todos os itens. |
| RN13 | Uma nota pode ter até 50 itens de checklist, cada um com até 200 caracteres; itens em branco são descartados e a ordem é a informada. |
| RN14 | O percentual de conclusão é arredondado a partir de `100 × concluídos / total`; sem itens, não há percentual nem barra de progresso. |
| RN15 | O post-it usa verde-menta para prioridade Baixa, amarelo para Média e coral para Alta, com descrição sem truncamento e quebras de linha preservadas. |
| RN16 | O tema padrão é Sistema; a preferência manual (Sistema, Claro ou Escuro) fica no navegador e volta ao tema do sistema se o armazenamento não estiver disponível. |
| RN17 | Em Development, migrations e seed rodam na inicialização; o seed só popula quando notas e categorias estão vazias e nunca roda fora de Development. |
| RN18 | No filtro de categorias, a busca filtra apenas categorias não selecionadas; selecionadas permanecem fixas no início e, exibidas por largura, ficam visíveis apenas as selecionadas e as mais recentes que couberem no espaço, sendo as demais reveladas pela busca. Com JavaScript, clicar em categoria ou em Aplicar no calendário envia o filtro automaticamente (sem botão Filtrar) e o texto de busca é preservado após o envio. |
| RN19 | Editar, excluir e alternar tema são ações somente de ícone, com nome acessível. No desktop com mouse, editar/excluir ficam ocultos até hover ou foco; em telas pequenas ou dispositivos sem hover, permanecem visíveis. |
| RN20 | A data do evento é opcional e representa um dia do calendário local; o horário também é opcional. Horário sem data é inválido, data sem horário representa um evento de dia inteiro e cada nota tem no máximo um evento, sem recorrência. Limpar a data remove também o horário e a antecedência de notificação. |
| RN21 | A antecedência de notificação só existe quando há evento e aceita os valores 5, 15, 30, 60 ou 1.440 minutos (1 dia); sem escolha, a nota não gera notificação. Para eventos de dia inteiro, o horário de referência do aviso é 09:00 no fuso local do navegador. Alterar data, horário ou antecedência reagenda o aviso. |
| RN22 | O filtro por data usa `dataInicio` e `dataFim` inclusivos; quando apenas um limite é informado, o período é aberto naquele lado, e quando os dois são iguais o filtro representa um dia específico. Data inicial posterior à final é rejeitada com mensagem de validação. |
| RN23 | Categorias continuam com semântica **OU**; o filtro por data atua em **E** com as categorias. Com filtro de data ativo, notas sem evento não aparecem. "Limpar filtro" remove categorias e datas, e o filtro completo é preservado ao alternar itens de checklist. |
| RN24 | O calendário exibe somente notas ativas com evento no mês visualizado, começando a semana na segunda-feira; notas sem evento não aparecem. A visão abre no mês atual e clicar em um dia leva à listagem de notas filtrada por aquela data. |
| RN25 | A notificação é disparada quando o horário de referência do evento menos a antecedência é alcançado, apenas com a aplicação aberta. O mesmo aviso não se repete para a mesma nota, data, horário e antecedência; avisos vencidos há mais de 24 horas não são exibidos retroativamente. Sem permissão do navegador, o aviso aparece na própria página. |

## 7. Riscos e pontos em aberto

| Ponto | Risco | Recomendação |
|-------|-------|--------------|
| Campos da nota opcionais | Lista com itens sem identificação e formulários vazios | Fallback "(Sem título)"; reavaliar a obrigatoriedade após uso real. |
| Sem busca nem paginação | Lista degrada com muitas notas | Monitorar volume; busca e paginação são os primeiros candidatos ao próximo ciclo. |
| Sem autenticação | Qualquer pessoa com acesso ao app vê todas as notas | Executar localmente ou em rede privada; autenticação é evolução futura. |
| Sem lixeira | Usuário não consegue desfazer sozinho uma exclusão | Documentar o comportamento; avaliar restauração em ciclo futuro. |
| Ordenação fixa | Prioridade não influencia a ordem da lista | Prioridade é apenas visual no MVP; ordenação por prioridade fica para depois. |
| Notificação depende da aba aberta | Usuário pode não receber o aviso com o navegador ou a aba fechada | Aceito nesta fase; Web Push fica registrado como evolução futura. |
| Permissão de notificação negada | Aviso do navegador não é exibido | Fallback de aviso na própria página e indicação clara do estado da permissão. |
| Evento sem hora | Aviso de dia inteiro precisa de um horário de referência | Referência fixa às 09:00 locais, documentada no formulário e nas regras. |
| Sem fuso por evento | Evento exibido em fuso diferente do cadastrado | Data e horário representam o calendário local do usuário único; fuso por evento fica fora do escopo. |
| Calendário em telas pequenas | Grade mensal pode ficar apertada | Layout compacto e responsivo, com rolagem/empilhamento quando necessário; validar nos dois temas. |

## 8. Critérios de aceite do MVP

- [ ] Nota pode ser criada, editada, listada e excluída.
- [ ] Nota aceita zero, uma ou várias categorias.
- [ ] Categoria pode ser criada, renomeada, listada e excluída.
- [ ] Categoria duplicada (mesmo ignorando caixa) é rejeitada com mensagem clara.
- [ ] Excluir categoria remove o vínculo e preserva as notas.
- [ ] Filtro com várias categorias usa semântica OU.
- [ ] Filtro de categorias permite busca local, destaca e fixa as selecionadas e preserva a seleção ao aplicar.
- [ ] Limpar o filtro restaura a lista completa.
- [ ] Notas excluídas não aparecem na listagem, no filtro ou na edição.
- [ ] Prioridade inválida é rejeitada; prioridade omitida assume Média.
- [ ] Validações exibem mensagens no formulário sem perder os dados digitados.
- [ ] Dados de exemplo são criados em banco vazio, sem checklists, e reiniciar não duplica registros.
- [ ] A aplicação abre diretamente na seção de notas com post-its exibindo descrição e cor por prioridade.
- [ ] Checklist opcional funciona com percentual, toggle no post-it e edição no formulário.
- [ ] Tema automático segue o sistema e o botão manual alterna Sistema, Claro e Escuro com persistência.
- [ ] Ações principais da interface exibem ícones, editar/excluir aparecem ao hover no desktop e permanecem visíveis no mobile, e o filtro destacado continua legível nos dois temas.
- [ ] Nota aceita data de evento opcional, horário opcional (dia inteiro quando ausente) e uma antecedência de notificação válida; data sem hora e hora sem data seguem as regras definidas.
- [ ] Filtro por dia específico e por intervalo funciona combinado com categorias, fica na URL e é preservado no toggle de checklist.
- [ ] Aba Calendário exibe as notas agendadas no mês, começa na segunda-feira, navega entre meses e abre as notas filtradas ao clicar em um dia.
- [ ] Notificações são exibidas no navegador com a aplicação aberta quando permitidas, sem duplicidade, e têm aviso visual na página como alternativa.
- [ ] Interface em PT-BR e navegável em telas pequenas nos dois temas.

## 9. Evolução do produto

| Etapa | Entrega |
|-------|---------|
| MVP (Fases 0–5) | CRUD de notas e categorias, relacionamento N:N, filtro OU, prioridade, post-its, checklist, tema e dados de exemplo. |
| Fase de features adicionais | Agenda com data/horário em notas, filtro por dia/período, aba Calendário e notificações no navegador com antecedência configurável. |
| Fases 6 e 7 (adiadas) | Homologação e aceite; depois, busca textual, paginação, ordenação por prioridade, testes automatizados, autenticação e lixeira. |
| Futuro | Web Push em segundo plano, recorrência de eventos, integração com calendários externos e compartilhamento. |

## 10. Referências

- [Documento técnico](./tdd.md) — decisões técnicas, arquitetura, modelo de dados, riscos técnicos e roadmap de implementação em fases.
