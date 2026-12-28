using DotnetMvcFirst.Data;
using DotnetMvcFirst.Dtos.Products;
using DotnetMvcFirst.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetMvcFirst.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/products")]
[ServiceFilter(typeof(ApiSignatureFilter))]
public class ProductsApiController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> Get()
    {
        var products = await db.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .Select(product => new ProductDto
            {
                Name = product.Name,
                Price = product.Price
            })
            .ToListAsync();

        return Ok(products);
    }
}
