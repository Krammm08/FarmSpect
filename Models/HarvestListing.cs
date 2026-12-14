using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmSpect.Models;

public class HarvestListing
{
    public int Id { get; set; }

    [Required]
    public string ProducerId { get; set; } = string.Empty;
    public ApplicationUser? Producer { get; set; }

    [Required]
    public int CropId { get; set; }
    public Crop? Crop { get; set; }

    [StringLength(120)]
    public string? Title { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, Range(0.01, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PricePerKg { get; set; }

    [Required, Range(0, 1000000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal StockKg { get; set; }

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Region { get; set; } = string.Empty; // CAR, Region III, Region IV-A, NCR

    [Required, StringLength(30)]
    public string FulfillmentType { get; set; } = "Both"; // Pickup, Delivery, Both

    [StringLength(255)]
    public string? ImagePath { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
