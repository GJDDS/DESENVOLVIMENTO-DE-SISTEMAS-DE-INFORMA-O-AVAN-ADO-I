using Biblioteca.Domain.Repositories;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Service.Services;

public sealed class AutorService(IAutorRepository autorRepository)
{
    public Task<IReadOnlyList<Autor>> ListarAsync(CancellationToken cancellationToken = default) =>
        autorRepository.ListarAsync(cancellationToken);

    public Task<Autor?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        autorRepository.ObterPorIdAsync(id, cancellationToken);

    public async Task<Autor> CadastrarAsync(Autor autor, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(autor.Nome))
            throw new ArgumentException("O nome do autor é obrigatório.", nameof(autor));

        await autorRepository.AdicionarAsync(autor, cancellationToken);
        await autorRepository.SalvarAsync(cancellationToken);
        return autor;
    }

    public async Task<Autor> AtualizarAsync(Autor autor, CancellationToken cancellationToken = default)
    {
        var existente = await autorRepository.ObterPorIdAsync(autor.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Autor não encontrado.");

        if (string.IsNullOrWhiteSpace(autor.Nome))
            throw new ArgumentException("O nome do autor é obrigatório.", nameof(autor));

        existente.Nome = autor.Nome;
        existente.Nacionalidade = autor.Nacionalidade;
        existente.AnoNascimento = autor.AnoNascimento;
        autorRepository.Atualizar(existente);
        await autorRepository.SalvarAsync(cancellationToken);
        return existente;
    }

    public async Task ExcluirAsync(int autorId, CancellationToken cancellationToken = default)
    {
        var autor = await autorRepository.ObterPorIdAsync(autorId, cancellationToken)
            ?? throw new KeyNotFoundException("Autor não encontrado.");

        if (await autorRepository.PossuiLivrosAsync(autorId, cancellationToken))
            throw new InvalidOperationException("Não é possível excluir um autor que possui livros cadastrados.");

        autorRepository.Remover(autor);
        await autorRepository.SalvarAsync(cancellationToken);
    }
}
