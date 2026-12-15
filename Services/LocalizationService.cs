namespace FarmSpect.Services;

public class LocalizationService
{
    public const string CookieName = "FarmSpect.Lang";
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly Dictionary<string, string> _en = new()
    {
        ["Nav_Analytics"] = "Analytics",
        ["Nav_Shop"] = "Shop",
        ["Nav_LogPrice"] = "Log Price",
        ["Nav_Admin"] = "Admin",
        ["Nav_Account"] = "Account",
        ["Nav_Login"] = "Login",
        ["Nav_Register"] = "Register",
        ["Nav_Logout"] = "Logout",
        ["Home_Welcome"] = "Welcome to FarmSpect",
        ["Home_Subtitle"] = "Real-time agricultural price analytics across Luzon.",
        ["No_Data"] = "No Data Recorded Yet."
    };

    private static readonly Dictionary<string, string> _tl = new()
    {
        ["Nav_Analytics"] = "Pagsusuri",
        ["Nav_Shop"] = "Tindahan",
        ["Nav_LogPrice"] = "Magtala ng Presyo",
        ["Nav_Admin"] = "Admin",
        ["Nav_Account"] = "Account",
        ["Nav_Login"] = "Mag-login",
        ["Nav_Register"] = "Magrehistro",
        ["Nav_Logout"] = "Mag-logout",
        ["Home_Welcome"] = "Maligayang pagdating sa FarmSpect",
        ["Home_Subtitle"] = "Real-time na pagsusuri ng presyo ng ani sa Luzon.",
        ["No_Data"] = "Wala Pang Naitalang Datos."
    };

    public LocalizationService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string CurrentLang =>
    _httpContextAccessor.HttpContext?.Request.Cookies[CookieName] == "tl" ? "tl" : "en";
    public bool IsTagalog => CurrentLang == "tl";

    // Looks up Tagalog if active; falls back to English if missing (PDF Function 4)
     public string T(string key)
    {
        if (IsTagalog && _tl.TryGetValue(key, out var tlValue) && !string.IsNullOrWhiteSpace(tlValue))
        {
            return tlValue;
        }
        return _en.TryGetValue(key, out var enValue) ? enValue : key;
    }
}