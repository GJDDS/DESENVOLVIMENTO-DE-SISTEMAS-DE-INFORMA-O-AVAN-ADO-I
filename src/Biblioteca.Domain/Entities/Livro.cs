using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Domain.Entities;

public sealed class Livro
{
    public int Id { get; set; }
    [Range(1, int.MaxValue)]
    public int AutorId { get; set; }

    [Required, StringLength(180)]
    public string Titulo { get; set; } = string.Empty;

    [Range(1450, 2100)]
    public int AnoPublicacao { get; set; }
    public bool Disponivel { get; set; } = true;
    public Autor? Autor { get; set; }
}
