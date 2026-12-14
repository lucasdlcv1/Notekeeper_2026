using Microsoft.EntityFrameworkCore;
using NoteKeeper.Domain.Entities;
using NoteKeeper.Domain.Enums;

namespace NoteKeeper.Infrastructure.Persistence.Seed;

public static class NoteKeeperSeeder
{
    public static async Task SeedAsync(
        NoteKeeperDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        if (await dbContext.Notes.AnyAsync(cancellationToken) ||
            await dbContext.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var trabalho = new Category { Titulo = "Trabalho" };
        var pessoal = new Category { Titulo = "Pessoal" };
        var estudos = new Category { Titulo = "Estudos" };

        var notes = new[]
        {
            new Note
            {
                Titulo = "Revisar proposta comercial",
                Descricao = "Conferir escopo, prazos e valores antes de enviar ao cliente.",
                Prioridade = NotePriority.Alta,
                Categorias = new List<Category> { trabalho }
            },
            new Note
            {
                Titulo = "Finalizar apresentação trimestral",
                Descricao = "Consolidar os resultados do trimestre e preparar os próximos passos.\nValidar os números com o time.",
                Prioridade = NotePriority.Media,
                Categorias = new List<Category> { trabalho, estudos }
            },
            new Note
            {
                Titulo = "Planejar compras da semana",
                Descricao = "Montar a lista de mercado e conferir o que já existe na despensa.",
                Prioridade = NotePriority.Media,
                Categorias = new List<Category> { pessoal }
            },
            new Note
            {
                Titulo = "Renovar receita do bolo",
                Descricao = "Testar uma versão com menos açúcar para o fim de semana.",
                Prioridade = NotePriority.Baixa,
                Categorias = new List<Category> { pessoal }
            },
            new Note
            {
                Titulo = "Estudar Entity Framework Core",
                Descricao = "Revisar consultas com Include, split queries e filtros globais.",
                Prioridade = NotePriority.Alta,
                Categorias = new List<Category> { estudos }
            },
            new Note
            {
                Titulo = "Ideia para projeto pessoal",
                Descricao = "Anotar a ideia de um organizador de leituras com metas mensais.",
                Prioridade = NotePriority.Baixa,
                Categorias = new List<Category>()
            }
        };

        dbContext.Categories.AddRange(trabalho, pessoal, estudos);
        dbContext.Notes.AddRange(notes);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
