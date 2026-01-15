using Eshop.ProductsService.Application.CreateProduct.CreateProduct;
using MediatR;

namespace Eshop.ProductsService.Application.ProductFeature.GetProductById;
public record GetProductByIdQuery(Guid ProductId) : IRequest<ProductResponse>;

