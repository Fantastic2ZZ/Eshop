using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.ProductsService.Core.Entities;
public interface IProductsRepository
{
    Task<Product> AddProduct(Product product);
    Task<Product?> GetProductById(Guid productId);
}
