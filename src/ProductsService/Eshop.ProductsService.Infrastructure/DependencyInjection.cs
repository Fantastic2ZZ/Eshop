using Eshop.ProductsService.Core.Entities;
using Eshop.ProductsService.Infrastructure.Context;
using Eshop.ProductsService.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.ProductsService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("ProductsDbConnectionString")!;
        services.AddDbContext<ProductsDbContext>(options => options.UseSqlServer(connectionString));
        services.AddTransient<IProductsRepository, ProductsRepository>();
        services.AddTransient<IProductsRepository, ProductsRepository>();
        return services;
    }

}
