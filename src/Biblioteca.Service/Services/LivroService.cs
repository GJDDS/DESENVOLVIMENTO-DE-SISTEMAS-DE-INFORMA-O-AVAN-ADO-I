using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Service.Services;

public sealed class LivroService(ILivroRepository livroRepository, IAutorRepository autorRepository)
{
    public Task<IReadOnlyList<Livro>> ListarAsync(CancellationToken cancellationToken = default) =>
        livroRepository.ListarComAutorAsync(cancellationToken);

    public Task<Livro?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        livroRepository.ObterPorIdAsync(id, cancellationToken);

    public async Task<Livro> CadastrarAsync(Livro livro, CancellationToken cancellationToken = default)
    {
        livro.Autor = await ValidarAsync(livro, cancellationToken);

        await livroRepository.AdicionarAsync(livro, cancellationToken);
        await livroRepository.SalvarAsync(cancellationToken);
        return livro;
    }

    public async Task<Livro> AtualizarAsync(Livro livro, CancellationToken cancellationToken = default)
    {
        var existente = await livroRepository.ObterPorIdAsync(livro.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Livro não encontrado.");

        var autor = await ValidarAsync(livro, cancellationToken);
        existente.Titulo = livro.Titulo;
        existente.AutorId = livro.AutorId;
        existente.Autor = autor;
        existente.AnoPublicacao = livro.AnoPublicacao;
        existente.Disponivel = livro.Disponivel;
        livroRepository.Atualizar(existente);
        await livroRepository.SalvarAsync(cancellationToken);
        return existente;
    }

    public async Task ExcluirAsync(int id, CancellationToken cancellationToken = default)
    {
        var livro = await livroRepository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Livro não encontrado.");

        livroRepository.Remover(livro);
        await livroRepository.SalvarAsync(cancellationToken);
    }

    private async Task<Biblioteca.Domain.Entities.Autor> ValidarAsync(
        Livro livro,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
            throw new ArgumentException("O título do livro é obrigatório.", nameof(livro));

        var anoAtual = DateTime.UtcNow.Year;
        if (livro.AnoPublicacao < 1450 || livro.AnoPublicacao > anoAtual)
            throw new ArgumentOutOfRangeException(
                nameof(livro.AnoPublicacao),
                $"O ano de publicação deve estar entre 1450 e {anoAtual}.");

        return await autorRepository.ObterPorIdAsync(livro.AutorId, cancellationToken)
            ?? throw new ArgumentException("O autor informado não foi encontrado.", nameof(livro.AutorId));
    }
}
