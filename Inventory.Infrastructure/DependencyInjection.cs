using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;
using Inventory.Infrastructure.Services;

namespace Inventory.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") 
                ?? configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("ConnectionStrings__DefaultConnection environment variable or configuration is required");
            services.AddDbContext<InventoryDbContext>(options =>
                options.UseSqlServer(connectionString));
            services.AddScoped<IDbConnectionFactory>(sp => new DbConnectionFactory(connectionString));
            services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
            services.AddScoped<IProductReadRepository, ProductReadRepository>();
            services.AddScoped<IInventoryMovementReadRepository, InventoryMovementReadRepository>();
            services.AddScoped<IProductStockReadRepository, ProductStockReadRepository>();
            services.AddScoped<ICategoryWriteRepository, CategoryWriteRepository>();
            services.AddScoped<IProductWriteRepository, ProductWriteRepository>();
            services.AddScoped<IInventoryMovementWriteRepository, InventoryMovementWriteRepository>();
            services.AddScoped<IProductStockWriteRepository, ProductStockWriteRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IInventoryMovementRepository, InventoryMovementRepository>();
            services.AddScoped<IProductStockRepository, ProductStockRepository>();
            services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
            return services;
        }
    }
}

