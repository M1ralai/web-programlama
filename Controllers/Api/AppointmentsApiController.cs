using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.DTOs;
using VeterinaryClinic.Services;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Controllers.Api;

[ApiController, Route("api/appointments"), Authorize, IgnoreAntiforgeryToken, ServiceFilter(typeof(VeterinaryClinic.Filters.ApiAntiforgeryFilter))]
public class AppointmentsApiController(AppointmentService appointments) : ControllerBase
{
    [HttpGet("available")] public async Task<ActionResult<List<AvailableSlot>>> Available(int serviceId, DateOnly date, int? appointmentId) => await appointments.Available(serviceId, date, appointmentId);
    [HttpGet("{id:int}")] public async Task<ActionResult<AppointmentDto>> Get(int id) => AppointmentService.ToDto(await appointments.Get(id));
    [HttpPost]
    public async Task<IActionResult> Create(AppointmentInput input)
    {
        var item = await appointments.Create(input); return CreatedAtAction(nameof(Get), new { id = item.Id }, AppointmentService.ToDto(item));
    }
}
