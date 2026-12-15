using FarmSpect.Data;
using Microsoft.EntityFrameworkCore;
using FarmSpect.ViewModels;

namespace FarmSpect.Services
{
    public class PriceLogService
    {
        private readonly ApplicationDbContext _context;

        public PriceLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PriceBoardViewModel> GetPriceBoardAsync(string? region, string lang = "EN")
        {
            var query = _context.PriceLogs
                .Include(p => p.Crop)
                .Include(p => p.Producer)
                .Where(p => p.Status == "Active");

            if (!string.IsNullOrWhiteSpace(region))
            {
                query = query.Where(p => p.Region == region);
            }

            var logs = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PriceLogItemViewModel
                {
                    CropNameEn = p.Crop != null ? p.Crop.NameEn : "Unknown",
                    CropNameTl = p.Crop != null ? p.Crop.NameTl : "Hindi alam",
                    PricePerKg = p.PricePerKg,
                    City = p.City,
                    Region = p.Region,
                    ProducerName = p.Producer != null ? p.Producer.FullName : "Farmer",
                    IsVerified = p.Producer != null && p.Producer.VerificationStatus == "Verified"
                 })
                .ToListAsync();

            return new PriceBoardViewModel
            {
                SelectedRegion = region,
                Language = lang == "TL" ? "TL" : "EN",
                Logs = logs
            };
        }
    }
}