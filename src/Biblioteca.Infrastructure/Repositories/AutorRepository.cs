using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

public sealed class AutorRepository(BibliotecaDbContext context) : IAutorRepository
{
    public Task<Autor?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Autores.FirstOrDefaultAsync(autor => autor.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Autor>> ListarAsync(CancellationToken cancellationToken = default) =>
        await context.Autores.AsNoTracking().OrderBy(autor => autor.Nome).ToListAsync(cancellationToken);

    public Task<bool> PossuiLivrosAsync(int autorId, CancellationToken cancellationToken = default) =>
        context.Livros.AnyAsync(livro => livro.AutorId == autorId, cancellationToken);

    public async Task AdicionarAsync(Autor autor, CancellationToken cancellationToken = default) =>
        await context.Autores.AddAsync(autor, cancellationToken);

    public void Atualizar(Autor autor) => context.Autores.Update(autor);

    public void Remover(Autor autor) => context.Autores.Remove(autor);

    public Task SalvarAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
