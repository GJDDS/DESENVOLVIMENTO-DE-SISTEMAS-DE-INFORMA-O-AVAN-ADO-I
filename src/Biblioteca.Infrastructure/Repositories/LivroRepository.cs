using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

public sealed class LivroRepository(BibliotecaDbContext context) : ILivroRepository
{
    public Task<Livro?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Livros.Include(livro => livro.Autor)
            .FirstOrDefaultAsync(livro => livro.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Livro>> ListarComAutorAsync(CancellationToken cancellationToken = default) =>
        await context.Livros.AsNoTracking()
            .Include(livro => livro.Autor)
            .OrderBy(livro => livro.Titulo)
            .ToListAsync(cancellationToken);

    public async Task AdicionarAsync(Livro livro, CancellationToken cancellationToken = default) =>
        await context.Livros.AddAsync(livro, cancellationToken);

    public void Atualizar(Livro livro) => context.Livros.Update(livro);

    public void Remover(Livro livro) => context.Livros.Remove(livro);

    public Task SalvarAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
