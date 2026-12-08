using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Services;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Controllers;

[Authorize]
public class PetsController(PetService pets, CurrentUser user, ClinicClock clock) : Controller
{
    public async Task<IActionResult> Index() => View(await pets.List());
    public async Task<IActionResult> Details(int id) { ViewBag.Today = clock.Today; return View(await pets.Get(id)); }
    public async Task<IActionResult> Edit(int id = 0)
    {
        if (user.IsAdmin) ViewBag.Owners = await pets.Owners();
        if (id == 0) return View(new PetInput { BirthDate = clock.Today });
        var item = await pets.Get(id);
        return View(new PetInput { Id = id, OwnerId = item.OwnerId, Name = item.Name, Species = item.Species, Breed = item.Breed, BirthDate = item.BirthDate, Weight = item.Weight });
    }
    [HttpPost]
    public async Task<IActionResult> Edit(PetInput input)
    {
        if (ModelState.IsValid) { try { var id = await pets.Save(input); return RedirectToAction(nameof(Details), new { id }); } catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); } }
        if (user.IsAdmin) ViewBag.Owners = await pets.Owners(); return View(input);
    }
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try { await pets.Delete(id); } catch (ClinicException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Admin,Veterinarian")]
    public async Task<IActionResult> Vaccination(int petId, int id = 0)
    {
        var pet = await pets.Get(petId); ViewBag.PetName = pet.Name;
        if (id == 0) return View(new VaccinationInput { PetId = petId, VaccinationDate = clock.Today });
        var item = pet.Vaccinations.SingleOrDefault(x => x.Id == id);
        return item is null ? NotFound() : View(new VaccinationInput { Id = id, PetId = petId, VaccineName = item.VaccineName, VaccinationDate = item.VaccinationDate, NextDoseDate = item.NextDoseDate });
    }
    [Authorize(Roles = "Admin,Veterinarian"), HttpPost]
    public async Task<IActionResult> Vaccination(VaccinationInput input)
    {
        ViewBag.PetName = (await pets.Get(input.PetId)).Name;
        if (ModelState.IsValid) { try { await pets.SaveVaccination(input); return RedirectToAction(nameof(Details), new { id = input.PetId }); } catch (ClinicException ex) { ModelState.AddModelError("", ex.Message); } }
        return View(input);
    }
    [Authorize(Roles = "Admin,Veterinarian"), HttpPost]
    public async Task<IActionResult> DeleteVaccination(int petId, int id)
    {
        await pets.DeleteVaccination(petId, id); return RedirectToAction(nameof(Details), new { id = petId });
    }
}
