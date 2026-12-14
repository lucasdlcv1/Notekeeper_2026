# Tasks

> Change retrospectivo: as tarefas abaixo refletem o que já foi entregue na Fase 2. A verificação registrada combina inspeção do código, `dotnet build` e o checklist manual do TDD.

## 1. Domínio e persistência

- [x] 1.1 Criar a entidade `Category` com `Id`, `Titulo`, `CriadoEm`, `AtualizadoEm` e navegação para notas; verificado pela compilação do projeto `NoteKeeper.Domain`
- [x] 1.2 Configurar `CategoryConfiguration` com tabela `Categories`, título `nvarchar(60)` obrigatório, collation `SQL_Latin1_General_CP1_CI_AS` e índice único `IX_Categories_Titulo`; verificado pela presença do índice na migration `InitialCreate`
- [x] 1.3 Aplicar timestamps automáticos no `NoteKeeperDbContext` (criação define ambos, edição renova `AtualizadoEm` e preserva `CriadoEm`); verificado por inspeção de `ApplyAuditTimestamps`
- [x] 1.4 Manter a FK `NoteCategories.CategoryId` com `ON DELETE CASCADE` e a exclusão lógica de notas fora dessa cascata; verificado em `NoteConfiguration`

## 2. Application

- [x] 2.1 Definir `ICategoryRepository` com listagem, busca por id, verificação de título e operações de escrita; verificado pela compilação do projeto `NoteKeeper.Application`
- [x] 2.2 Implementar `CategoryRepository` com listagem ordenada por título, `AsNoTracking`, checagem de unicidade ignorando a própria categoria e conversão de `SqlException` 2601/2627 em `DuplicateCategoryTitleException`; verificado por inspeção e build
- [x] 2.3 Criar `CategoryInput`, `CategoryDto`, `ICategoryService` e `CategoryService` com normalização por `Trim`, validação, criação, edição e exclusão; verificado pela compilação e pelos testes manuais do TDD
- [x] 2.4 Criar `CategoryInputValidator` com título obrigatório e limite de 60 caracteres; verificado por inspeção das regras e pelo checklist manual de validação
- [x] 2.5 Registrar `ICategoryService`, `IValidator<CategoryInput>` e `ICategoryRepository` na DI; verificado pela inicialização da aplicação sem erro de resolução

## 3. Web

- [x] 3.1 Criar `CategoryListItemViewModel`, `CategoryFormViewModel` e `CategoryDeleteViewModel`; verificado pela compilação do projeto `NoteKeeper.Web`
- [x] 3.2 Implementar `CategoriesController` com Index, Create (GET/POST), Edit (GET/POST), Delete (GET/POST), `[ValidateAntiForgeryToken]` nos POST e respostas 404 para ids inexistentes; verificado por inspeção das rotas e build
- [x] 3.3 Mapear `AppValidationException` para `ModelState` e preservar os dados digitados; verificado pelo fluxo de erro das views de criação e edição
- [x] 3.4 Criar as views de listagem, criação, edição, exclusão e o partial `_Form`, com estado vazio, confirmação de exclusão e mensagens de sucesso; verificado por inspeção das views e navegação manual
- [x] 3.5 Incluir o link "Categorias" na navegação e exibir as datas em hora local no formato `dd/MM/yyyy HH:mm`; verificado em `_Layout.cshtml` e `Index.cshtml`

## 4. Verificação da fase

- [x] 4.1 Executar `dotnet build NoteKeeper.slnx` e confirmar zero erros e zero avisos; executado em 11/12/2026 com sucesso
- [x] 4.2 Validar criação, renomeação, listagem e exclusão de categorias pelo checklist manual do TDD; registrado como concluído na Fase 2
- [x] 4.3 Validar a rejeição de duplicatas "Trabalho", "trabalho" e " TRABALHO " com mensagem amigável; coberto pelo item 8 do checklist manual do TDD
- [x] 4.4 Validar que renomear uma categoria mantém as notas vinculadas e que excluir uma categoria preserva as notas; coberto pelos itens 9 e 10 do checklist manual do TDD, com revalidação prevista após a Fase 4
- [x] 4.5 Validar estado vazio, navegação responsiva e respostas 404 para categorias inexistentes; coberto pelos itens 13 e 15 do checklist manual do TDD

## Workflow follow-up

- Arquivar a change após a revisão, criando a spec principal em `openspec/specs/categories/spec.md`.
- Verificar o resultado arquivado com `openspec validate --specs`.
