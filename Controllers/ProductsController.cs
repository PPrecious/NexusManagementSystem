using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusManagementSystem.Data;
using NexusManagementSystem.Models;
using NexusManagementSystem.Services;

namespace NexusManagementSystem.Controllers;

[Authorize]
public class ProductsController(
    NexusDbContext db,
    IMessagePublisher publisher) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search) ||
                p.SKU.Contains(search) ||
                p.Brand.Contains(search));
        }

        var products = await query
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(products);
    }

    [Authorize(Roles = "SystemAdmin,QAManager")]
    public IActionResult Create()
    {
        return View(new Product());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SystemAdmin,QAManager")]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
            return View(product);

        db.Products.Add(product);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                nameof(product.SKU),
                "That SKU already exists.");

            return View(product);
        }

        await publisher.PublishAsync(
            $"ProductCreated:{product.Id}",
            HttpContext.RequestAborted);

        return RedirectToAction(nameof(Index));
    }
}