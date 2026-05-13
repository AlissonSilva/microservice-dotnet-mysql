using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Supplier.Application.Interfaces;
using Supplier.Application.Services;
using Supplier.Domain.Interfaces;
using Supplier.Infrastructure.Data;
using Supplier.Infrastructure.Repositories;

namespace Supplier.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSupplierInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<SupplierDbContext>(options =>
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString),
                mySqlOptions => mySqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null)));

        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<ISupplierService, SupplierService>();

        return services;
    }
}
