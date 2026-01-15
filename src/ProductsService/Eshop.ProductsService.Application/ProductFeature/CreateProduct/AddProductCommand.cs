using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.ProductsService.Application.CreateProduct.CreateProduct;
public record AddProductCommand(Guid ProductId,string ProductName,string Category, double UnitPrice,int Quantity) : IRequest<ProductResponse>;

public record ProductResponse(Guid ProductId, string? ProductName, string? Category, double UnitPrice, int Quantiy)
{
    public ProductResponse() : this(default, default, default, default, default)
    {
        
    }
}
