using Biblioteca.Domain.Entities;
using Biblioteca.Service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.Web.Controllers;

public sealed class LivrosController(LivroService livroService, AutorService autorService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await livroService.ListarAsync(cancellationToken));

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await CarregarAutoresAsync(null, cancellationToken);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Livro livro, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await CarregarAutoresAsync(livro.AutorId, cancellationToken);
            return View(livro);
        }

        try
        {
            await livroService.CadastrarAsync(livro, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarAutoresAsync(livro.AutorId, cancellationToken);
            return View(livro);
        }
    }

    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
            return NotFound();

        var livro = await livroService.ObterPorIdAsync(id.Value, cancellationToken);
        if (livro is null)
            return NotFound();

        await CarregarAutoresAsync(livro.AutorId, cancellationToken);
        return View(livro);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Livro livro, CancellationToken cancellationToken)
    {
        if (id != livro.Id)
            return NotFound();
        if (!ModelState.IsValid)
        {
            await CarregarAutoresAsync(livro.AutorId, cancellationToken);
            return View(livro);
        }

        try
        {
            await livroService.AtualizarAsync(livro, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex) when (ex is ArgumentException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarAutoresAsync(livro.AutorId, cancellationToken);
            return View(livro);
        }
    }

    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
            return NotFound();

        var livro = await livroService.ObterPorIdAsync(id.Value, cancellationToken);
        return livro is null ? NotFound() : View(livro);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            await livroService.ExcluirAsync(id, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private async Task CarregarAutoresAsync(int? autorSelecionado, CancellationToken cancellationToken)
    {
        var autores = await autorService.ListarAsync(cancellationToken);
        ViewData["AutorId"] = new SelectList(autores, nameof(Autor.Id), nameof(Autor.Nome), autorSelecionado);
    }
}
