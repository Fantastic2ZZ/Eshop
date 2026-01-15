using Eshop.ProductsService.Core.Entities;
using Eshop.ProductsService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.ProductsService.Infrastructure.Repository;
public class ProductsRepository(ProductsDbContext productsDbContext) : IProductsRepository
{
    public async Task<Product> AddProduct(Product product)
    {
        await productsDbContext.Products.AddAsync(product);
        await productsDbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> GetProductById(Guid productId)
    {
        return await productsDbContext.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
    }
}
