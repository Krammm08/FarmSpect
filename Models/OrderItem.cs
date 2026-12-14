using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmSpect.Models;

public class OrderItem
{
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [Required]
    public int HarvestListingId { get; set; }
    public HarvestListing? HarvestListing { get; set; }

    [Required, Range(0.01, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal QuantityKg { get; set; }

    // Snapshot of PricePerKg at the time of checkout so future price edits don't alter past orders
    [Required, Range(0.01, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
}
