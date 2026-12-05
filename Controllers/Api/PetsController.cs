using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.DTOs;
using VeterinaryClinic.Services;
namespace VeterinaryClinic.Controllers.Api;

[ApiController, Route("api/pets"), Authorize]
public class PetsController(PatientQueryService patients) : ControllerBase
{
    [HttpGet("{id:int}/vaccinations")] public async Task<ActionResult<VaccinationScheduleDto>> Vaccinations(int id) => await patients.Vaccinations(id);
}
