using Biblioteca.Infrastructure.Repositories;
using Biblioteca.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Biblioteca.Infrastructure.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Biblioteca")
            ?? throw new InvalidOperationException("A conexão 'Biblioteca' não foi configurada.");

        services.AddDbContext<BibliotecaDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IAutorRepository, AutorRepository>();
        services.AddScoped<ILivroRepository, LivroRepository>();
        return services;
    }
}
