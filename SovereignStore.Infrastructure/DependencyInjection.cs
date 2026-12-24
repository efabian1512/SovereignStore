using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Interfaces;
using SovereignStore.Infrastructure.Persistence;
using SovereignStore.Infrastructure.Repositories;
using SovereignStore.Infrastructure.Security;


namespace SovereignStore.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Register AppDbContext with a connection string (e.g., SQL Server or SQLite)
        services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // 2. Register the repositories
        services.AddScoped<IProductRepository, ProductRepository>();

        // Register services

        services.AddScoped<IPasswordHasher, PasswordHasherService>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();


        return services;
    }

}
