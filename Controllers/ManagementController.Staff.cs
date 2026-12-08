using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Services;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Controllers;

public partial class ManagementController
{
    public async Task<IActionResult> Veterinarians() => View(await staff.List(true));
    private async Task StaffChoices() { ViewBag.Services = await clinic.Services(true); ViewBag.Specialties = await staff.Specialties(); }
    public async Task<IActionResult> Veterinarian(int id = 0)
    {
        await StaffChoices();
        if (id == 0) return View(new VeterinarianInput());
        var vet = (await staff.List(true)).SingleOrDefault(x => x.Id == id);
        if (vet is null) return NotFound();
        ViewBag.Availabilities = vet.Availabilities;
        return View(new VeterinarianInput { Id = id, FullName = vet.User.FullName, Email = vet.User.Email!, Description = vet.Description, IsActive = vet.IsActive, ServiceIds = vet.Services.Select(x => x.Id).ToList(), SpecialtyIds = vet.Specialties.Select(x => x.Id).ToList() });
    }
    [HttpPost]
    public async Task<IActionResult> Veterinarian(VeterinarianInput input)
    {
        if (ModelState.IsValid) { try { await staff.Save(input); return RedirectToAction(nameof(Veterinarians)); } catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); } }
        await StaffChoices();
        ViewBag.Availabilities = (await staff.List(true)).SingleOrDefault(x => x.Id == input.Id)?.Availabilities;
        input.Password = null; ModelState.Remove(nameof(input.Password)); return View(input);
    }
    [HttpPost] public async Task<IActionResult> DeleteVeterinarian(int id) { await staff.Delete(id); return RedirectToAction(nameof(Veterinarians)); }
    public async Task<IActionResult> Specialties() => View(await staff.Specialties());
    [HttpPost]
    public async Task<IActionResult> Specialty(SpecialtyInput input)
    {
        if (!ModelState.IsValid) { TempData["Error"] = "Uzmanlık bilgilerini kontrol edin."; return RedirectToAction(nameof(Specialties)); }
        try { await staff.SaveSpecialty(input); } catch (ClinicException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Specialties));
    }
    [HttpPost]
    public async Task<IActionResult> DeleteSpecialty(int id)
    {
        try { await staff.DeleteSpecialty(id); } catch (ClinicException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Specialties));
    }
    [HttpPost]
    public async Task<IActionResult> Availability(AvailabilityInput input)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Gün ve saatleri kontrol edin.";
        else { try { await staff.SaveAvailability(input); TempData["Success"] = "Müsaitlik kaydedildi."; } catch (ClinicException ex) { TempData["Error"] = ex.Message; } }
        return RedirectToAction(nameof(Veterinarian), new { id = input.VeterinarianId });
    }
}
