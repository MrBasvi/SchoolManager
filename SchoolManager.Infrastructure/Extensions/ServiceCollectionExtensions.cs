using SchoolManager.Domain.Abstractions;
using SchoolManager.Domain.Models;
using SchoolManager.Infrastructure.Data;
using SchoolManager.Infrastructure.Data.Mappers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SchoolManager.Infrastructure.Extensions;

/// <summary>
/// Регистрирует сервисы слоя Infrastructure в DI-контейнере.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SchoolManager");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'SchoolManager' is not configured.");
        }

        services.AddSingleton<IDbConnectionFactory>(_ => new SqliteConnectionFactory(connectionString));
        services.AddScoped<IEntityMapper<School>, SchoolMapper>();
        services.AddScoped<IEntityMapper<Class>, SchoolClassMapper>();
        services.AddScoped<IEntityMapper<Student>, StudentMapper>();
        services.AddScoped(typeof(IRepository<>), typeof(SqliteRepository<>));
        services.AddScoped<DatabaseInitializer>();

        return services;
    }
}
