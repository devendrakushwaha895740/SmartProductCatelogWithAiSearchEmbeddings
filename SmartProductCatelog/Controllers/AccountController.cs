using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SmartProductCatalog.Models;

namespace SmartProductCatalog.Controllers;

public class AccountController(IConfiguration configuration) : Controller
{
    [HttpGet] public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { UserName = configuration["DemoUser:UserName"] ?? "demo" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);
        var user = configuration["DemoUser:UserName"] ?? "demo";
        var password = configuration["DemoUser:Password"] ?? "ChangeMe!123";
        if (model.UserName != user || model.Password != password) { ModelState.AddModelError(string.Empty, "Invalid login."); return View(model); }
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, user) }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return LocalRedirect(returnUrl ?? Url.Action("Index", "Products")!);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return RedirectToAction(nameof(Login)); }
}
