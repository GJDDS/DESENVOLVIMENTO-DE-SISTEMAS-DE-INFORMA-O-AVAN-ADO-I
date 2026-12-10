using Biblioteca.Domain.Entities;
using Biblioteca.Service.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

public sealed class AutoresController(AutorService autorService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await autorService.ListarAsync(cancellationToken));

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Autor autor, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(autor);

        try
        {
            await autorService.CadastrarAsync(autor, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(autor.Nome), ex.Message);
            return View(autor);
        }
    }

    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
            return NotFound();

        var autor = await autorService.ObterPorIdAsync(id.Value, cancellationToken);
        return autor is null ? NotFound() : View(autor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Autor autor, CancellationToken cancellationToken)
    {
        if (id != autor.Id)
            return NotFound();
        if (!ModelState.IsValid)
            return View(autor);

        try
        {
            await autorService.AtualizarAsync(autor, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(autor.Nome), ex.Message);
            return View(autor);
        }
    }

    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
            return NotFound();

        var autor = await autorService.ObterPorIdAsync(id.Value, cancellationToken);
        return autor is null ? NotFound() : View(autor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            await autorService.ExcluirAsync(id, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erro"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
