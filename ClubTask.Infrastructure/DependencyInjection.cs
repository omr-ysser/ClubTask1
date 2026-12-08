using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Infrastructure.Persistence;
using ClubTask.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ClubTask.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.TryAddSingleton<TimeProvider>(TimeProvider.System);
        services.AddScoped<AuditAndSoftDeleteInterceptor>();

        services.AddDbContext<AppDbContext>((provider, options) =>
        {
            options.UseSqlServer(connectionString);

            options.AddInterceptors(
                provider.GetRequiredService<AuditAndSoftDeleteInterceptor>());
        });

        services.AddScoped<IAppDbContext>(provider =>
            provider.GetRequiredService<AppDbContext>());

        return services;
    }
}