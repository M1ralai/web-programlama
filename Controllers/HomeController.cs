using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Services;
namespace VeterinaryClinic.Controllers;

public class HomeController(ClinicService clinic, StaffService staff) : Controller
{
    public async Task<IActionResult> Index() => View(await clinic.Get());
    public async Task<IActionResult> Services() => View(await clinic.Services());
    public async Task<IActionResult> Veterinarians() => View(await staff.List());
    public IActionResult Error() => Problem("İşlem tamamlanamadı. Lütfen tekrar deneyin.");
}
