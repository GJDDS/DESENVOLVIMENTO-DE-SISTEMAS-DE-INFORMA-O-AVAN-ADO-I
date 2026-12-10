using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Web.Models;

public sealed class LivroRequest
{
    [Required, StringLength(180)]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int AutorId { get; set; }

    [Range(1450, 2100)]
    public int AnoPublicacao { get; set; }

    public bool Disponivel { get; set; } = true;
}
