using System.ComponentModel.DataAnnotations;

namespace NexusManagementSystem.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(40)]
    public string SKU { get; set; } = "";

    [Required]
    [StringLength(160)]
    public string Name { get; set; } = "";

    [StringLength(80)]
    public string Brand { get; set; } = "";

    [StringLength(80)]
    public string Category { get; set; } = "";

    [Range(0, 100000000)]
    public decimal UnitPrice { get; set; }

    [Range(0, 1000000)]
    public int StockQuantity { get; set; }

    public int ReorderLevel { get; set; } = 5;

    public DateTime CreatedUtc { get; set; } =
        DateTime.UtcNow;
}