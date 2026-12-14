using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmSpect.Models;

public class Crop
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string NameEn { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string NameTl { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty; // Highland Vegetable, Lowland Vegetable, Grain, Root Crop

    // Sanity range used before a region has at least 3 verified price logs
    [Range(0.01, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal BaselineMin { get; set; }

    [Range(0.01, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal BaselineMax { get; set; }

    [StringLength(255)]
    public string? ImageUrl { get; set; }

    public ICollection<PriceLog> PriceLogs { get; set; } = new List<PriceLog>();
    public ICollection<HarvestListing> HarvestListings { get; set; } = new List<HarvestListing>();
}
