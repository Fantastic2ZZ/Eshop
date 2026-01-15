namespace Eshop.ProductsService.Application.Exceptions;
public class ProductNotFoundException(Guid productId) : Exception($"No product was found with id {productId}");
