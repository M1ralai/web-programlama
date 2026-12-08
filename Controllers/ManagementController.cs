using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Services;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Controllers;

[Authorize(Roles = "Admin")]
public partial class ManagementController(ClinicService clinic, StaffService staff) : Controller
{
    public IActionResult Index() => View();
    public async Task<IActionResult> Clinic()
    {
        var item = await clinic.Get(); ViewBag.Hours = item.WorkingHours.OrderBy(x => x.DayOfWeek).ToList();
        return View(new ClinicInput { Name = item.Name, Address = item.Address, Phone = item.Phone });
    }
    [HttpPost]
    public async Task<IActionResult> Clinic(ClinicInput input)
    {
        if (ModelState.IsValid) { try { await clinic.SaveClinic(input); TempData["Success"] = "Klinik bilgileri kaydedildi."; return RedirectToAction(nameof(Clinic)); } catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); } }
        ViewBag.Hours = (await clinic.Get()).WorkingHours; return View(input);
    }
    [HttpPost]
    public async Task<IActionResult> Hours(HoursInput input)
    {
        if (!ModelState.IsValid) { TempData["Error"] = "Gün ve saatleri kontrol edin."; return RedirectToAction(nameof(Clinic)); }
        try { await clinic.SaveHours(input); TempData["Success"] = "Çalışma saatleri kaydedildi."; }
        catch (ClinicException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Clinic));
    }
    public async Task<IActionResult> Services() => View(await clinic.Services(true));
    public async Task<IActionResult> Service(int id = 0)
    {
        if (id == 0) return View(new ServiceInput());
        var item = (await clinic.Services(true)).SingleOrDefault(x => x.Id == id);
        return item is null ? NotFound() : View(new ServiceInput { Id = id, Name = item.Name, Description = item.Description, DurationMinutes = item.DurationMinutes, Price = item.Price, IsActive = item.IsActive });
    }
    [HttpPost]
    public async Task<IActionResult> Service(ServiceInput input)
    {
        if (ModelState.IsValid) { try { await clinic.SaveService(input); return RedirectToAction(nameof(Services)); } catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); } }
        return View(input);
    }
    [HttpPost] public async Task<IActionResult> DeleteService(int id) { await clinic.DeleteService(id); return RedirectToAction(nameof(Services)); }
}
