using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusManagementSystem.Data;

namespace NexusManagementSystem.Controllers;

[Authorize]
public class HomeController(
    NexusDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount =
            await db.Products.CountAsync();

        ViewBag.LowStockCount =
            await db.Products.CountAsync(
                p => p.StockQuantity <= p.ReorderLevel);

        ViewBag.PendingInspections =
            await db.Inspections.CountAsync(
                i => i.Result == "Pending");

        ViewBag.RecentInspections =
            await db.Inspections
                .Include(i => i.Product)
                .OrderByDescending(i => i.InspectedUtc)
                .Take(6)
                .ToListAsync();

        return View();
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View();
    }
}