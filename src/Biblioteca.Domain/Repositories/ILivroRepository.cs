using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Repositories;

public interface ILivroRepository
{
    Task<Livro?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Livro>> ListarComAutorAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(Livro livro, CancellationToken cancellationToken = default);
    void Atualizar(Livro livro);
    void Remover(Livro livro);
    Task SalvarAsync(CancellationToken cancellationToken = default);
}
