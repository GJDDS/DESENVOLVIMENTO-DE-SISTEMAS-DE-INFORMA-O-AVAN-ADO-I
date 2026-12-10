namespace Biblioteca.Web.Models;

public sealed record LivroResponse(
    int Id,
    string Titulo,
    int AutorId,
    string Autor,
    int AnoPublicacao,
    bool Disponivel);
