using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusManagementSystem.Data;
using NexusManagementSystem.Models;

namespace NexusManagementSystem.Controllers;

[Authorize(Roles = "SystemAdmin,QAManager,Inspector")]
public class InspectionsController(
    NexusDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var inspections = await db.Inspections
            .Include(i => i.Product)
            .OrderByDescending(i => i.InspectedUtc)
            .ToListAsync();

        return View(inspections);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await db.Products
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(new Inspection
        {
            InspectorName = User.Identity?.Name ?? "Inspector"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Inspection item)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Products = await db.Products
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(item);
        }

        item.InspectedUtc = DateTime.UtcNow;

        db.Inspections.Add(item);

        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}