using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Domain.Entities;

public sealed class Autor
{
    public int Id { get; set; }
    [Required, StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Nacionalidade { get; set; } = string.Empty;

    [Range(1, 2100)]
    public int AnoNascimento { get; set; }
    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}
