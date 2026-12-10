using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Data;

public sealed class BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : DbContext(options)
{
    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Livro> Livros => Set<Livro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autor>(entity =>
        {
            entity.HasKey(autor => autor.Id);
            entity.Property(autor => autor.Nome).HasMaxLength(120).IsRequired();
            entity.Property(autor => autor.Nacionalidade).HasMaxLength(80).IsRequired();
            entity.HasMany(autor => autor.Livros)
                .WithOne(livro => livro.Autor)
                .HasForeignKey(livro => livro.AutorId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Livro>(entity =>
        {
            entity.HasKey(livro => livro.Id);
            entity.Property(livro => livro.Titulo).HasMaxLength(180).IsRequired();
        });
    }
}
