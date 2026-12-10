using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Repositories;

public interface IAutorRepository
{
    Task<Autor?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Autor>> ListarAsync(CancellationToken cancellationToken = default);
    Task<bool> PossuiLivrosAsync(int autorId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Autor autor, CancellationToken cancellationToken = default);
    void Atualizar(Autor autor);
    void Remover(Autor autor);
    Task SalvarAsync(CancellationToken cancellationToken = default);
}
