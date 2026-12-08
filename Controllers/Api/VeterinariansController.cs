using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.DTOs;
using VeterinaryClinic.Services;
namespace VeterinaryClinic.Controllers.Api;

[ApiController, Route("api/veterinarians")]
public class VeterinariansController(StaffService staff) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<List<VeterinarianDto>>> Get(int? serviceId) => (await staff.List(serviceId: serviceId)).Select(x => new VeterinarianDto(x.Id, x.User.FullName, x.Description, x.Specialties.Select(s => s.Name).ToList(), x.Services.Where(s => s.IsActive).Select(s => new ServiceDto(s.Id, s.Name, s.DurationMinutes, s.Price)).ToList())).ToList();
}
