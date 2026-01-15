using AutoMapper;
using Eshop.ProductsService.Core.Entities;
using MediatR;

namespace Eshop.ProductsService.Application.CreateProduct.CreateProduct;

public class AddProductCommandHandler(IProductsRepository productsRepository,IMapper mapper) : IRequestHandler<AddProductCommand, ProductResponse>
{


    public async Task<ProductResponse> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        var product = mapper.Map<Product>(request);
        await productsRepository.AddProduct(product);
        return mapper.Map<ProductResponse>(product);
        
    }
}
