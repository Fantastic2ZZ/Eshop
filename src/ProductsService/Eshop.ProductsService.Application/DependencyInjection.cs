using Eshop.ProductsService.Application.CreateProduct.CreateProduct;
using Eshop.ProductsService.Application.Mapper;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.ProductsService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg=> { },typeof(ProductMappingProfile));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<AddProductCommand>());
        return services;
    }

}
