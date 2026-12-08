using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.Models;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Services;

public class ClinicService(ClinicDbContext db, CurrentUser user, WriteGate gate)
{
    public Task<Clinic> Get() => db.Clinics.Include(x => x.WorkingHours).SingleAsync();
    public Task<List<Service>> Services(bool all = false)
    {
        if (all) user.RequireAdmin();
        return db.Services.Where(x => all || x.IsActive).OrderBy(x => x.Name).ToListAsync();
    }
    public async Task SaveClinic(ClinicInput input)
    {
        user.RequireAdmin(); InputValidation.Check(input);
        var clinic = await Get(); clinic.Name = input.Name.Trim(); clinic.Address = input.Address.Trim(); clinic.Phone = input.Phone;
        await db.SaveChangesAsync();
    }
    public async Task SaveHours(HoursInput input)
    {
        user.RequireAdmin(); InputValidation.Check(input);
        await gate.Semaphore.WaitAsync();
        try
        {
            var schedules = await db.VeterinarianAvailabilities.Where(x => x.DayOfWeek == input.DayOfWeek).ToListAsync();
            if (schedules.Any(x => input.Closed || x.StartTime < input.StartTime || x.EndTime > input.EndTime))
                throw new ClinicException("Önce bu günün veteriner müsaitliklerini düzenleyin.");
            var appointments = await db.Appointments.Where(x => x.Status == AppointmentStatus.Pending || x.Status == AppointmentStatus.Approved).ToListAsync();
            if (appointments.Any(x => x.StartTime.DayOfWeek == input.DayOfWeek && (input.Closed || TimeOnly.FromDateTime(x.StartTime) < input.StartTime || TimeOnly.FromDateTime(x.StartTime.AddMinutes(x.DurationMinutes)) > input.EndTime)))
                throw new ClinicException("Bu saatlerde aktif randevu bulunuyor.", 409);
            var clinic = await Get(); var hour = clinic.WorkingHours.SingleOrDefault(x => x.DayOfWeek == input.DayOfWeek);
            if (input.Closed) { if (hour is not null) db.Remove(hour); }
            else
            {
                if (hour is null) { hour = new ClinicWorkingHour { ClinicId = clinic.Id, DayOfWeek = input.DayOfWeek }; db.Add(hour); }
                hour.StartTime = input.StartTime; hour.EndTime = input.EndTime;
            }
            await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task SaveService(ServiceInput input)
    {
        user.RequireAdmin(); InputValidation.Check(input);
        if (decimal.Round(input.Price, 2) != input.Price) throw new ClinicException("Ücret en fazla iki ondalık basamak içerebilir.");
        await gate.Semaphore.WaitAsync();
        try
        {
            var service = input.Id == 0 ? new Service() : await db.Services.FindAsync(input.Id) ?? throw new ClinicException("Hizmet bulunamadı.", 404);
            service.Name = input.Name.Trim(); service.Description = input.Description?.Trim() ?? ""; service.Price = input.Price; service.DurationMinutes = input.DurationMinutes; service.IsActive = input.IsActive;
            if (service.Id == 0) db.Add(service);
            await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task DeleteService(int id)
    {
        user.RequireAdmin(); await gate.Semaphore.WaitAsync();
        try
        {
            var item = await db.Services.Include(x => x.Veterinarians).SingleOrDefaultAsync(x => x.Id == id) ?? throw new ClinicException("Hizmet bulunamadı.", 404);
            if (await db.Appointments.AnyAsync(x => x.ServiceId == id)) item.IsActive = false;
            else { item.Veterinarians.Clear(); db.Remove(item); }
            await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
}
