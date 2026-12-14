# NoteKeeper — Planejamento de Produto

**Status:** MVP definido — Fases 0–4 concluídas; Fase 5 pendente
**Última atualização:** 14/12/2026
**Documento técnico:** [tdd.md](./tdd.md) — decisões de arquitetura, modelo de dados, comportamentos, critérios técnicos e roadmap de implementação.
**Fase 4:** interface de notas, filtro OU e confirmação de exclusão implementados e validados manualmente.

---

## 1. Visão

NoteKeeper é uma aplicação web pessoal para registrar notas rápidas com prioridade e organizá-las em categorias reutilizáveis. O valor está em encontrar rapidamente o que importa: a lista de notas pode ser filtrada por uma ou várias categorias, e cada nota exibe sua prioridade — Baixa, Média ou Alta.

## 2. Problema e proposta

Ideias, tarefas e lembretes se acumulam em lugares diferentes e perdem contexto. O NoteKeeper centraliza esse conteúdo em notas simples, com dois eixos de organização:

- **Prioridade**, para saber o que atacar primeiro.
- **Categorias**, para agrupar assuntos e filtrar a lista.

Proposta do MVP: CRUD de notas e categorias, relacionamento muitos-para-muitos entre elas e filtro de notas por categoria.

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

### 3.3 Fora do escopo do MVP

- Autenticação, cadastro e permissões.
- Compartilhamento de notas entre pessoas.
- Busca textual, ordenação configurável e paginação.
- Anexos, rich text, lembretes, notificações e etiquetas além das categorias.
- API pública ou endpoints REST para consumo externo.
- SPA, projeto de frontend separado, aplicativo mobile e integração com calendário.
- Tela de lixeira/restauração de notas excluídas (não há restauração pela interface no MVP).

## 4. Escopo do MVP

### 4.1 Incluído

- CRUD completo de notas (criar, listar, editar e excluir com confirmação).
- CRUD completo de categorias (criar, listar, editar e excluir com confirmação).
- Associação de **zero ou várias** categorias por nota.
- Filtro da lista de notas por uma ou várias categorias, com semântica **OU**.
- Prioridade em três níveis: Baixa, Média e Alta.
- Dados de exemplo na primeira execução para demonstrar o filtro.
- Interface em português do Brasil, responsiva e navegável em telas pequenas.

### 4.2 Jornada principal

1. O usuário abre a lista de notas e vê as mais recentes, com prioridade e categorias.
2. Marca uma ou mais categorias no filtro e a lista passa a mostrar notas que tenham **qualquer** uma delas.
3. Cria uma nota informando título, descrição, prioridade e categorias (opcionais).
4. Edita a nota para ajustar conteúdo ou categorias.
5. Exclui uma nota após confirmação; ela deixa de aparecer na lista.
6. Gerencia categorias: cria, renomeia e exclui — ao excluir, as notas continuam existindo sem aquela categoria.

## 5. Requisitos funcionais

| ID | Requisito | Critério de aceite |
|----|-----------|--------------------|
| RF01 | Criar nota | O formulário aceita título, descrição, prioridade e zero ou mais categorias; ao salvar, a nota aparece na listagem. |
| RF02 | Editar nota | O formulário carrega os valores atuais, incluindo as categorias marcadas; ao salvar, a listagem reflete a alteração e a data de atualização é renovada. |
| RF03 | Excluir nota | A exclusão pede confirmação e a nota deixa de aparecer na listagem e em qualquer filtro; não há restauração pela interface no MVP. |
| RF04 | Listar notas | A lista mostra identificação da nota, prioridade, categorias e data de criação; notas excluídas ficam ocultas. |
| RF05 | Gerenciar vínculos | Uma nota pode ter nenhuma, uma ou várias categorias; ao editar, o conjunto salvo é exatamente o marcado. |
| RF06 | Criar categoria | Título é obrigatório, normalizado (trim) e único sem diferenciar maiúsculas de minúsculas. |
| RF07 | Editar categoria | Permite renomear mantendo a regra de unicidade; as notas vinculadas continuam associadas. |
| RF08 | Excluir categoria | Pede confirmação, remove os vínculos e preserva todas as notas; a categoria deixa de aparecer no filtro. |
| RF09 | Filtrar notas | Ao marcar N categorias, a lista mostra notas que tenham **pelo menos uma** delas; sem seleção, mostra todas. |
| RF10 | Limpar filtro | Um comando limpa a seleção e restaura a lista completa. |
| RF11 | Dados de exemplo | Em banco vazio, a aplicação cria categorias e notas de exemplo para demonstrar o filtro. |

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

## 7. Riscos e pontos em aberto

| Ponto | Risco | Recomendação |
|-------|-------|--------------|
| Campos da nota opcionais | Lista com itens sem identificação e formulários vazios | Fallback "(Sem título)"; reavaliar a obrigatoriedade após uso real. |
| Sem busca nem paginação | Lista degrada com muitas notas | Monitorar volume; busca e paginação são os primeiros candidatos ao próximo ciclo. |
| Sem autenticação | Qualquer pessoa com acesso ao app vê todas as notas | Executar localmente ou em rede privada; autenticação é evolução futura. |
| Sem lixeira | Usuário não consegue desfazer sozinho uma exclusão | Documentar o comportamento; avaliar restauração em ciclo futuro. |
| Ordenação fixa | Prioridade não influencia a ordem da lista | Prioridade é apenas visual no MVP; ordenação por prioridade fica para depois. |

## 8. Critérios de aceite do MVP

- [ ] Nota pode ser criada, editada, listada e excluída.
- [ ] Nota aceita zero, uma ou várias categorias.
- [ ] Categoria pode ser criada, renomeada, listada e excluída.
- [ ] Categoria duplicada (mesmo ignorando caixa) é rejeitada com mensagem clara.
- [ ] Excluir categoria remove o vínculo e preserva as notas.
- [ ] Filtro com várias categorias usa semântica OU.
- [ ] Limpar o filtro restaura a lista completa.
- [ ] Notas excluídas não aparecem na listagem, no filtro ou na edição.
- [ ] Prioridade inválida é rejeitada; prioridade omitida assume Média.
- [ ] Validações exibem mensagens no formulário sem perder os dados digitados.
- [ ] Dados de exemplo são criados em banco vazio.
- [ ] Interface em PT-BR e navegável em telas pequenas.

## 9. Evolução do produto

| Etapa | Entrega |
|-------|---------|
| MVP | CRUD de notas e categorias, relacionamento N:N, filtro OU, prioridade e dados de exemplo. |
| Próximo ciclo | Busca textual, paginação e ordenação por prioridade. |
| Futuro | Autenticação multiusuário, lixeira/restauração e compartilhamento. |

## 10. Referências

- [Documento técnico](./tdd.md) — decisões técnicas, arquitetura, modelo de dados, riscos técnicos e roadmap de implementação em fases.
