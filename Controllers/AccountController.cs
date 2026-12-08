using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Services;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Controllers;

public class AccountController(AccountService accounts) : Controller
{
    [HttpGet] public IActionResult Register() => View(new RegisterInput());
    [HttpPost]
    public async Task<IActionResult> Register(RegisterInput input)
    {
        if (!ModelState.IsValid) return View(input);
        try { await accounts.Register(input); return RedirectToAction(nameof(Panel)); }
        catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); return View(input); }
    }
    [HttpGet] public IActionResult Login() => View(new LoginInput());
    [HttpPost]
    public async Task<IActionResult> Login(LoginInput input, string? returnUrl)
    {
        if (!ModelState.IsValid) return View(input);
        try { await accounts.Login(input); return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction(nameof(Panel)); }
        catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); return View(input); }
    }
    [Authorize, HttpPost] public async Task<IActionResult> Logout() { await accounts.Logout(); return RedirectToAction("Index", "Home"); }
    [Authorize] public IActionResult Panel() => View();
}
