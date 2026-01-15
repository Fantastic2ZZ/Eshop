using Eshop.ProductsService.Application.CreateProduct.CreateProduct;
using Eshop.ProductsService.Application.Exceptions;
using Eshop.ProductsService.Application.ProductFeature.GetProductById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Eshop.ProductsService.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProductsController(ISender sender) : ControllerBase
{

    // GET: api/<ProductsController>
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return new string[] { "value1", "value2" };
    }

    // GET api/<ProductsController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
        return "value";
    }

    // POST api/<ProductsController>
    [HttpPost]
    public async Task<IActionResult> AddProduct(AddProductCommand addProductCommand)
    {
        var result = await sender.Send(addProductCommand);
        return Ok(result);
    }

    // PUT api/<ProductsController>/5
    [HttpPut("{productId:guid}")]
    public async Task<IActionResult> GetProductById(Guid ProductId)
    {
        try
        {
            var result = await sender.Send(new GetProductByIdQuery(ProductId));          
            return Ok(result);
        }
        catch (ProductNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // DELETE api/<ProductsController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
}
