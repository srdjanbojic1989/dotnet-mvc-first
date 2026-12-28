using DotnetMvcFirst.Data;
using DotnetMvcFirst.Models;
using DotnetMvcFirst.ViewModels.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetMvcFirst.Controllers;

public class ProductsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await db.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .Select(product => new ProductListItemViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CreatedAtUtc = product.CreatedAtUtc
            })
            .ToListAsync();

        return View(new ProductIndexViewModel
        {
            Products = products,
            CanCreate = User.Identity?.IsAuthenticated == true
        });
    }

    [Authorize]
    public IActionResult Create()
    {
        return View(new ProductCreateViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        db.Products.Add(new Product
        {
            Name = model.Name.Trim(),
            Price = model.Price,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
