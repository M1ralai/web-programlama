using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Services;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Controllers;

[Authorize]
public partial class AppointmentsController(AppointmentService appointments, PetService pets, ClinicService clinic, StaffService staff, CurrentUser user) : Controller
{
    public async Task<IActionResult> Index() => View(await appointments.List());
    public async Task<IActionResult> Details(int id) => View(await appointments.Get(id));
    private async Task Choices()
    {
        ViewBag.Pets = await pets.List(); ViewBag.Services = await clinic.Services(); ViewBag.Vets = await staff.List();
    }
    public async Task<IActionResult> Create(int id = 0)
    {
        if (user.IsVeterinarian && !user.IsAdmin) return Forbid();
        await Choices();
        if (id == 0) return View(new AppointmentInput());
        var item = await appointments.Get(id);
        return View(new AppointmentInput { Id = id, PetId = item.PetId, ServiceId = item.ServiceId, VeterinarianId = item.VeterinarianId, StartTime = item.StartTime });
    }
    [HttpPost]
    public async Task<IActionResult> Create(AppointmentInput input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (input.Id == 0) { var item = await appointments.Create(input); return RedirectToAction(nameof(Details), new { id = item.Id }); }
                await appointments.Update(input); return RedirectToAction(nameof(Details), new { id = input.Id });
            }
            catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); }
        }
        await Choices(); return View(input);
    }
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try { await appointments.Delete(id); } catch (ClinicException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
