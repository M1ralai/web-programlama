using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Models;
using VeterinaryClinic.Services;
namespace VeterinaryClinic.Controllers;

public partial class AppointmentsController
{
    [HttpPost, Authorize(Roles = "Admin,Veterinarian")]
    public async Task<IActionResult> Transition(int id, AppointmentStatus status, string? note)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Randevu durumunu kontrol edin.";
        else { try { await appointments.Transition(id, status, note); TempData["Success"] = "Randevu durumu güncellendi."; } catch (ClinicException ex) { TempData["Error"] = ex.Message; } }
        return RedirectToAction(nameof(Details), new { id });
    }
}
