using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.DTOs;
using VeterinaryClinic.Services;
namespace VeterinaryClinic.Controllers.Api;

[ApiController, Route("api/reports"), Authorize(Roles = "Admin")]
public class ReportsController(ReportService reports) : ControllerBase
{
    [HttpGet("services")] public async Task<ActionResult<List<ServiceReportDto>>> Services() => await reports.Services();
}
