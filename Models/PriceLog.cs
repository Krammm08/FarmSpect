using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmSpect.Models;

public class PriceLog
{
    public int Id { get; set; }

    [Required]
    public string ProducerId { get; set; } = string.Empty;
    public ApplicationUser? Producer { get; set; }

    [Required]
    public int CropId { get; set; }
    public Crop? Crop { get; set; }

    [Required, Range(0.01, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PricePerKg { get; set; }

    [Required] public string City { get; set; } = string.Empty;
    [Required] public string Region { get; set; } = string.Empty;

    public bool IsFlaggedOutlier { get; set; } = false;
    public string Status { get; set; } = "Active"; // Active, Flagged, Removed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}