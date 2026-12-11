using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NexusManagementSystem.Data;
using NexusManagementSystem.Models;
using NexusManagementSystem.Services;

namespace NexusManagementSystem.Controllers;

[Authorize(Policy = "PhotoAccess")]
public class PhotosController(
    IPhotoStorage storage,
    NexusDbContext db,
    UserManager<NexusUser> userManager) : Controller
{
    [HttpGet]
    public IActionResult Upload()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> Upload(
        IFormFile? photo,
        CancellationToken cancellationToken)
    {
        if (photo == null || photo.Length == 0)
        {
            ModelState.AddModelError("", "Choose a photo.");
            return View();
        }

        if (photo.Length > 10 * 1024 * 1024)
        {
            ModelState.AddModelError(
                "",
                "Maximum photo size is 10 MB.");

            return View();
        }

        var allowedTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedTypes.Contains(photo.ContentType))
        {
            ModelState.AddModelError(
                "",
                "Only JPEG, PNG and WebP are allowed.");

            return View();
        }

        await using var stream = photo.OpenReadStream();

        var blobName = await storage.UploadAsync(
            stream,
            photo.FileName,
            photo.ContentType,
            cancellationToken);

        var user = await userManager.GetUserAsync(User);

        if (user == null)
            return Challenge();

        db.Photos.Add(new PhotoRecord
        {
            BlobName = blobName,
            OriginalFileName = Path.GetFileName(photo.FileName),
            UploadedByUserId = user.Id
        });

        await db.SaveChangesAsync();

        TempData["Message"] = "Photo uploaded successfully.";

        return RedirectToAction(nameof(Upload));
    }
}