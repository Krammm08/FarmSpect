using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmSpect.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    public string BuyerId { get; set; } = string.Empty;
    public ApplicationUser? Buyer { get; set; }

    [Required]
    public string ProducerId { get; set; } = string.Empty;
    public ApplicationUser? Producer { get; set; }

    [Required, Range(0.01, 10000000)]
    [Column(TypeName = "decimal(12,2)")]
    public decimal TotalAmount { get; set; }

    [Required, StringLength(30)]
    public string PaymentMethod { get; set; } = "COD"; // COD, Pickup, GCashMock

    [StringLength(100)]
    public string? PaymentReference { get; set; }

    [Required, StringLength(30)]
    public string FulfillmentType { get; set; } = "Delivery"; // Pickup, Delivery

    [StringLength(250)]
    public string? DeliveryAddress { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    [Required, StringLength(30)]
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Ready, Completed, Cancelled

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
