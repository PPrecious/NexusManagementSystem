using System.ComponentModel.DataAnnotations;

namespace NexusManagementSystem.Models;

public class PhotoRecord
{
    public int Id { get; set; }

    [Required]
    [StringLength(260)]
    public string BlobName { get; set; } = "";

    [Required]
    [StringLength(260)]
    public string OriginalFileName { get; set; } = "";

    [Required]
    public string UploadedByUserId { get; set; } = "";

    public DateTime UploadedUtc { get; set; } =
        DateTime.UtcNow;
}