using AutoMapper;
using Eshop.ProductsService.Application.CreateProduct.CreateProduct;
using Eshop.ProductsService.Application.Exceptions;
using Eshop.ProductsService.Core.Entities;
using Eshop.ProductsService.Infrastructure.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.ProductsService.Application.ProductFeature.GetProductById;
public class GetProductByIdQueryHandler(IProductsRepository productsRepository, IMapper mapper) : IRequestHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await productsRepository.GetProductById(request.ProductId);

        if (product == null)
            throw new ProductNotFoundException(request.ProductId);

        return mapper.Map<ProductResponse>(product);
    }
}
