using Biblioteca.Domain.Entities;
using Biblioteca.Service.Services;
using Biblioteca.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public sealed class LivrosController(LivroService livroService, AutorService autorService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LivroResponse>>> Listar(CancellationToken cancellationToken)
    {
        var livros = await livroService.ListarAsync(cancellationToken);
        return Ok(livros.Select(ParaResposta));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LivroResponse>> ObterPorId(int id, CancellationToken cancellationToken)
    {
        var livro = await livroService.ObterPorIdAsync(id, cancellationToken);
        return livro is null ? NotFound() : Ok(ParaResposta(livro));
    }

    [HttpPost]
    public async Task<ActionResult<LivroResponse>> Criar(
        LivroRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var livro = await livroService.CadastrarAsync(ParaEntidade(request), cancellationToken);
            var response = ParaResposta(livro);
            return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id }, response);
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LivroResponse>> Atualizar(
        int id,
        LivroRequest request,
        CancellationToken cancellationToken)
    {
        if (await livroService.ObterPorIdAsync(id, cancellationToken) is null)
            return NotFound();
        if (await autorService.ObterPorIdAsync(request.AutorId, cancellationToken) is null)
            return BadRequest(new { erro = "O autor informado não foi encontrado." });

        try
        {
            var livro = ParaEntidade(request);
            livro.Id = id;
            var atualizado = await livroService.AtualizarAsync(livro, cancellationToken);
            return Ok(ParaResposta(atualizado));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        try
        {
            await livroService.ExcluirAsync(id, cancellationToken);
            return Ok(new { mensagem = "Livro excluído." });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private static Livro ParaEntidade(LivroRequest request) => new()
    {
        Titulo = request.Titulo,
        AutorId = request.AutorId,
        AnoPublicacao = request.AnoPublicacao,
        Disponivel = request.Disponivel
    };

    private static LivroResponse ParaResposta(Livro livro) => new(
        livro.Id,
        livro.Titulo,
        livro.AutorId,
        livro.Autor?.Nome ?? string.Empty,
        livro.AnoPublicacao,
        livro.Disponivel);
}
