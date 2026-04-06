using Microsoft.Extensions.DependencyInjection;
using SchoolManager.Application.Services;

namespace SchoolManager.Application.Extensions;

/// <summary>
/// Методы расширения для регистрации Application-слоя в DI.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<SchoolService>();
        services.AddScoped<ClassService>();
        services.AddScoped<StudentService>();

        return services;
    }
}
