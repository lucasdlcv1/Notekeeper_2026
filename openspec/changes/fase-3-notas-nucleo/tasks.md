# Tasks

## 1. Contratos e DTOs da Application

- [x] 1.1 Criar `INoteRepository` com listagem filtrada, busca por identificador com categorias e operações de inclusão, atualização e exclusão; verificado pela compilação do projeto `NoteKeeper.Application`
- [x] 1.2 Criar `NoteInput`, `NoteDto` e `INoteService` com os campos e operações descritos na spec de notas; verificado pela compilação e pela revisão das assinaturas contra os requisitos
- [x] 1.3 Adicionar `GetByIdsAsync` a `ICategoryRepository` e implementar em `CategoryRepository` retornando categorias rastreadas pelo contexto; verificado pela compilação e pela inspeção de que a consulta não usa `AsNoTracking`

## 2. Validação e casos de uso

- [x] 2.1 Criar `NoteInputValidator` com limite de 120 caracteres para título, 4.000 para descrição e validação de prioridade pertencente ao enum; verificado pela compilação e inspeção das regras
- [x] 2.2 Implementar em `NoteService` a normalização de título/descrição, a execução do validador, a prioridade padrão `Media`, a resolução de categorias e a criação da nota; verificado pela compilação e pela revisão de que nenhuma gravação ocorre antes da validação
- [x] 2.3 Implementar em `NoteService` a listagem com filtro, a consulta por identificador e o mapeamento para `NoteDto` com categorias; verificado pela compilação e pela inspeção do mapeamento de prioridade, datas e categorias
- [x] 2.4 Implementar em `NoteService` a edição com sincronização exata de categorias e a exclusão lógica; verificado pela compilação e pela inspeção de que a coleção é limpa/repovoada e que `IsDeleted` é marcado
- [x] 2.5 Lançar `AppValidationException` com mensagem amigável e chave vazia quando alguma categoria informada não existir, antes de qualquer gravação; verificado pela inspeção dos fluxos de criação e edição

## 3. Persistência com EF Core

- [x] 3.1 Implementar `NoteRepository.GetAllAsync` com `AsNoTracking`, `Include` de categorias, filtro OU por `Any/Contains`, ordenação por `CriadoEm` e `Id` decrescentes e respeito ao query filter de soft delete; verificado pela compilação e inspeção da consulta
- [x] 3.2 Implementar `NoteRepository.GetByIdAsync` com `Include` de categorias e rastreamento para edição; verificado pela compilação e pela inspeção de que notas excluídas são ocultadas pelo filtro global
- [x] 3.3 Implementar `AddAsync` e `UpdateAsync` com `SaveChangesAsync`; verificado pela compilação e pela revisão de que `ApplyAuditTimestamps` define/renova as datas
- [x] 3.4 Implementar `DeleteAsync` como exclusão lógica (`IsDeleted = true`) e `SaveChangesAsync`; verificado pela compilação e pela inspeção de que nenhum `Remove` físico é executado

## 4. Composição de dependências

- [x] 4.1 Registrar `INoteService`, `NoteService`, `IValidator<NoteInput>` e `NoteInputValidator` em `AddApplication`; verificado pela compilação e pela inspeção do método de extensão
- [x] 4.2 Registrar `INoteRepository` e `NoteRepository` em `AddInfrastructure`; verificado pela compilação e pela inspeção do método de extensão

## 5. Verificação da fase

- [x] 5.1 Executar `dotnet build NoteKeeper.slnx` e confirmar zero erros e zero avisos; registrar o resultado da execução
- [x] 5.2 Revisar as regras contra a spec: soft delete oculta a nota, filtro sem seleção retorna todas, filtro múltiplo usa OU, edição salva o conjunto exato de categorias, prioridade inválida é rejeitada e datas são UTC; verificado por checklist de inspeção
- [x] 5.3 Confirmar que nenhuma migration ou alteração de schema foi criada; verificado por `git status` e pela ausência de arquivos novos em `src/NoteKeeper.Infrastructure/Migrations`
- [x] 5.4 Executar `openspec validate "fase-3-notas-nucleo" --strict` e confirmar que a change está válida
- [x] 5.5 Registrar que a validação funcional dos fluxos de notas (itens 1 a 7, 12 e 13 do checklist manual do TDD) ocorre na Fase 4, quando a interface existir

## Workflow follow-up

- Arquivar a change após o build limpo e a revisão das regras, consolidando a capability `notes` em `openspec/specs/notes/spec.md`.
- Antes da Fase 4, arquivar a `fase-2-categorias` caso ela ainda não tenha sido arquivada, para consolidar a capability `categories`.
- Verificar o resultado arquivado com `openspec validate --specs`.
