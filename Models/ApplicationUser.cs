using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FarmSpect.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string MobileNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Region { get; set; } = string.Empty; // CAR, Region III, Region IV-A, NCR

    public string VerificationStatus { get; set; } = "None"; // None, Pending, Verified, Rejected
    public string? ValidIdPath { get; set; }
}