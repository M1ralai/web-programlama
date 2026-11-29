using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Services;
namespace VeterinaryClinic.Controllers;

public class HomeController(ClinicService clinic) : Controller
{
    public async Task<IActionResult> Index() => View(await clinic.Get());
    public async Task<IActionResult> Services() => View(await clinic.Services());
    public IActionResult Error() => Problem("İşlem tamamlanamadı. Lütfen tekrar deneyin.");
}
