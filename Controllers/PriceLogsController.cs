using Microsoft.AspNetCore.Mvc;
using FarmSpect.Services;

namespace FarmSpect.Controllers
{
    public class PriceLogsController : Controller
    {
        private readonly PriceLogService _priceLogService;
        
        public PriceLogsController(PriceLogService priceLogService)
        {
            _priceLogService = priceLogService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? region, string lang = "EN")
        {
            var viewModel = await _priceLogService.GetPriceBoardAsync(region, lang);
            return View(viewModel);
        }
    }
}
