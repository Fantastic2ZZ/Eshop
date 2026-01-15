using AutoMapper;
using Eshop.ProductsService.Application.CreateProduct.CreateProduct;
using Eshop.ProductsService.Core.Entities;

namespace Eshop.ProductsService.Application.Mapper;
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<AddProductCommand, Product>();
        CreateMap<Product, ProductResponse>();
    }
}
