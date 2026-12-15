using FarmSpect.Services;
using Microsoft.AspNetCore.Mvc;
namespace FarmSpect.Controllers;
public class LanguageController : Controller
{
    [HttpPost]
    public IActionResult Toggle(string? returnUrl)
    {
        var current = Request.Cookies[LocalizationService.CookieName];
        var next = current == "tl" ? "en" : "tl";
        Response.Cookies.Append(LocalizationService.CookieName, next, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true
        });
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }
}