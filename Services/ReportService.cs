using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.DTOs;
using VeterinaryClinic.Models;
namespace VeterinaryClinic.Services;

public class ReportService(ClinicDbContext db, CurrentUser user)
{
    public async Task<List<ServiceReportDto>> Services()
    {
        user.RequireAdmin();
        var rows = await db.Appointments.Select(x => new { x.ServiceId, x.Status, x.Price }).ToListAsync();
        var services = await db.Services.OrderBy(x => x.Name).ToListAsync();
        return services.Select(s =>
        {
            var appointments = rows.Where(x => x.ServiceId == s.Id).ToList();
            var completed = appointments.Where(x => x.Status == AppointmentStatus.Completed).ToList();
            return new ServiceReportDto(s.Id, s.Name, appointments.Count, completed.Count, completed.Sum(x => x.Price));
        }).ToList();
    }
}
