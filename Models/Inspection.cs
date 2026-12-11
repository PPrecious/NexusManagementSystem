using NexusManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace NexusManagementSystem.Models;

public class Inspection
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public Product? Product { get; set; }

    [Required]
    [StringLength(80)]
    public string InspectorName { get; set; } = "";

    [Required]
    [StringLength(40)]
    public string Result { get; set; } = "Pending";

    [StringLength(2000)]
    public string Notes { get; set; } = "";

    public DateTime InspectedUtc { get; set; } =
        DateTime.UtcNow;
}