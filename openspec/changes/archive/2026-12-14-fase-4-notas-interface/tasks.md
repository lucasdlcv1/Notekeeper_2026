# Tasks

## 1. View models e helpers de exibição

- [x] 1.1 Criar `CategoryOptionViewModel`, `NoteListItemViewModel` e `NotesIndexViewModel` com os campos e flags de estado descritos no design; verificado pela compilação do projeto `NoteKeeper.Web` e pela revisão das propriedades
- [x] 1.2 Criar `NoteFormViewModel` com `Id?`, `Titulo?`, `Descricao?`, `Prioridade` padrão `Media`, `CategoriaIds` e `CategoriasDisponiveis`, incluindo DataAnnotations de 120/4.000 caracteres e prioridade válida; verificado pela compilação e pela inspeção das regras
- [x] 1.3 Criar `NoteDeleteViewModel` e os helpers de exibição de prioridade (nome em PT-BR e classe de badge) e de fallback de título; verificado pela compilação e pelo uso nos view models/views
- [x] 1.4 Atualizar `_ViewImports.cshtml` com os namespaces de notas e do enum de prioridade; verificado pela compilação das views e pela resolução dos tipos

## 2. NotesController

- [x] 2.1 Implementar `Index` com `int[]? categoriaIds`, remoção de duplicatas, carregamento sequencial de categorias e notas e mapeamento para `NotesIndexViewModel`; verificado pela compilação e pelo acesso a `/Notes` e `/Notes?categoriaIds=1`
- [x] 2.2 Implementar `Create` (GET/POST) com prioridade padrão Média, categorias disponíveis, validação de `ModelState`, tradução de `AppValidationException`, mensagem de sucesso e `[ValidateAntiForgeryToken]`; verificado pela compilação e pelo fluxo manual de criação
- [x] 2.3 Implementar `Edit` (GET/POST) com carregamento dos valores atuais, categorias marcadas, `NotFound` para id inexistente/excluído, validação e mensagem de sucesso; verificado pela compilação e pelo fluxo manual de edição
- [x] 2.4 Implementar `Delete` (GET/POST) com confirmação, exclusão lógica via serviço, `NotFound` para id inexistente/excluído e mensagem de sucesso; verificado pela compilação e pelo fluxo manual de exclusão
- [x] 2.5 Garantir que o controller dependa apenas de `INoteService` e `ICategoryService`, sem acessar `DbContext` ou entidades de domínio; verificado por inspeção do arquivo
- [x] 2.6 Recarregar as categorias disponíveis sempre que o formulário for devolvido por erro de `ModelState` ou `AppValidationException`; verificado pela inspeção dos fluxos de retorno e por um erro manual de validação

## 3. Views de listagem e filtro

- [x] 3.1 Criar `Views/Notes/Index.cshtml` com cabeçalho, botão "Nova nota", formulário GET de filtro com checkboxes `categoriaIds`, botão "Filtrar" e link "Limpar filtro"; verificado pela navegação e pela URL gerada com uma e duas categorias
- [x] 3.2 Exibir cada nota em card responsivo com título ou "(Sem título)", badge de prioridade, badges de categorias, data de criação em hora local e ações Editar/Excluir; verificado pela inspeção visual e pela comparação com os dados do banco
- [x] 3.3 Implementar os estados vazios distintos: sem notas, sem resultados para o filtro e sem categorias cadastradas, com os comandos correspondentes; verificado pela navegação manual para lista vazia e filtro sem resultados, e pela inspeção da condição da view para ausência de categorias
- [x] 3.4 Confirmar que a seleção do filtro permanece marcada ao recarregar a página e que notas sem categoria não aparecem quando há filtro ativo; verificado manualmente
- [x] 3.5 Verificar a semântica OU marcando duas categorias e confirmando que notas com apenas uma delas aparecem; verificado manualmente

## 4. Formulários e confirmação de exclusão

- [x] 4.1 Criar `Views/Notes/_Form.cshtml` com resumo de validação `ModelOnly`, título, descrição, select de prioridade com "Baixa/Média/Alta", checkboxes de categorias e aviso de que categorias são opcionais; verificado pela renderização e pela inspeção do HTML
- [x] 4.2 Criar `Views/Notes/Create.cshtml` e `Views/Notes/Edit.cshtml` com partial `_Form`, `Id` oculto na edição, botões Salvar/Cancelar e token antifalsificação; verificado pela compilação e pelo envio dos formulários
- [x] 4.3 Criar `Views/Notes/Delete.cshtml` com identificação da nota, fallback de título, aviso de que a ação não pode ser desfeita e formulário POST; verificado pela navegação e pelo cancelamento
- [x] 4.4 Confirmar que erros de validação preservam os dados digitados, exibem a mensagem no campo ou no resumo e mantêm as categorias disponíveis; verificado manualmente com título acima de 120 caracteres e com categoria inexistente

## 5. Navegação e apresentação

- [x] 5.1 Adicionar o link "Notas" à navegação principal em `_Layout.cshtml`; verificado pela navegação a partir de qualquer página
- [x] 5.2 Aplicar apenas ajustes pontuais de CSS, se necessários, priorizando utilitários Bootstrap; verificado pela inspeção visual e pela ausência de JavaScript novo
- [x] 5.3 Confirmar que listagem, filtro, formulários e ações permanecem utilizáveis em janela pequena; verificado pela inspeção da grade responsiva e dos utilitários Bootstrap (`col-12`, `col-md-6`, `col-xl-4`, `flex-wrap`)

## 6. Verificação da fase

- [x] 6.1 Executar `dotnet build NoteKeeper.slnx` e confirmar zero erros e zero avisos; registrar o resultado
- [x] 6.2 Executar os itens 1 a 7, 12, 13 e 15 do checklist manual do TDD, além do item 14 (HTML server-rendered, sem endpoints JSON); registrar os resultados
- [x] 6.3 Confirmar que não houve alteração em migrations, schema, `Application`, `Infrastructure` ou DI; verificado por `git status` e pela inspeção do diff
- [x] 6.4 Executar `openspec validate "fase-4-notas-interface" --strict` e confirmar que a change está válida

## 7. Documentação

- [x] 7.1 Atualizar o TDD: cabeçalho e §1 com as fases 0–4, status da Fase 3, status da Fase 4 e próximo passo para a Fase 5; verificado pela leitura das seções alteradas
- [x] 7.2 Atualizar o README: status do projeto e tabela de roadmap com as Fases 3 e 4 concluídas; verificado pela leitura das seções alteradas

## Workflow follow-up

- Arquivar a change após a validação manual e o build limpo, consolidando os requisitos de interface em `openspec/specs/notes/spec.md`.
- Verificar o resultado arquivado com `openspec validate --specs --strict`.
