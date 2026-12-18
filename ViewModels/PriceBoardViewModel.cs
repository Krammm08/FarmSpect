namespace FarmSpect.ViewModels
{
    public class PriceBoardViewModel
    {
        public string? SelectedRegion { get; set; }
        public string Language { get; set; } = "EN";
        public List<string> AvailableRegions { get; set; } = ["CAR", "Region III", "Region IV-A", "NCR"];
        public List<PriceLogItemViewModel> Logs { get; set; } = new();

    }

    public class PriceLogItemViewModel
    {
        public string CropNameEn { get; set; } = string.Empty;
        public string CropNameTl { get; set; } = string.Empty;
        public decimal PricePerKg { get; set; }
        public string City { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string ProducerName { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
    }
}
