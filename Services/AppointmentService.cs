using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.DTOs;
using VeterinaryClinic.Models;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Services;

public partial class AppointmentService(ClinicDbContext db, CurrentUser user, ClinicClock clock, WriteGate gate)
{
    private IQueryable<Appointment> Query() => db.Appointments.Include(x => x.Pet).Include(x => x.Veterinarian).ThenInclude(x => x.User).Include(x => x.Service);
    private IQueryable<Appointment> Visible()
    {
        var id = user.Id;
        return Query().Where(x => user.IsAdmin || x.Pet.OwnerId == id || (user.IsVeterinarian && x.Veterinarian.UserId == id && x.Veterinarian.IsActive));
    }
    public Task<List<Appointment>> List() => Visible().OrderByDescending(x => x.StartTime).ToListAsync();
    public async Task<Appointment> Get(int id) => await Visible().SingleOrDefaultAsync(x => x.Id == id) ?? throw new ClinicException("Randevu bulunamadı.", 404);
    public static AppointmentDto ToDto(Appointment x) => new(x.Id, x.PetId, x.Pet.Name, x.VeterinarianId, x.Veterinarian.User.FullName, x.Service.Name, x.StartTime, x.DurationMinutes, x.Price, x.Status.ToString(), x.ExaminationNote);
    private async Task<Service> ValidateReferences(AppointmentInput input)
    {
        if (user.IsVeterinarian && !user.IsAdmin) throw new ClinicException("Randevuyu hasta sahibi veya yönetici oluşturabilir.", 403);
        var ownerId = user.Id;
        if (!await db.Pets.AnyAsync(x => x.Id == input.PetId && (user.IsAdmin || x.OwnerId == ownerId))) throw new ClinicException("Hasta bulunamadı.", 404);
        var service = await db.Services.SingleOrDefaultAsync(x => x.Id == input.ServiceId && x.IsActive) ?? throw new ClinicException("Aktif hizmet bulunamadı.", 404);
        if (!await db.Veterinarians.AnyAsync(x => x.Id == input.VeterinarianId && x.IsActive && x.Services.Any(s => s.Id == input.ServiceId))) throw new ClinicException("Veteriner bu hizmeti sunmuyor.");
        return service;
    }
    private async Task ValidateTime(AppointmentInput input, int duration, int? excludedId = null)
    {
        var start = input.StartTime;
        if (DateOnly.FromDateTime(start) > clock.Today.AddYears(1)) throw new ClinicException("En fazla bir yıl sonrası için randevu oluşturabilirsiniz.");
        var end = start.AddMinutes(duration);
        if (start.Kind != DateTimeKind.Unspecified) throw new ClinicException("Tarihi saat dilimi eki olmadan Türkiye yerel saatiyle girin.");
        if (start <= clock.Now) throw new ClinicException("Geçmiş tarihe randevu oluşturulamaz.");
        if (start.Minute % 15 != 0 || start.Second != 0 || start.Ticks % TimeSpan.TicksPerSecond != 0) throw new ClinicException("Başlangıç saati 15 dakikalık aralıklardan biri olmalıdır.");
        var clinic = await db.ClinicWorkingHours.SingleOrDefaultAsync(x => x.DayOfWeek == start.DayOfWeek);
        var availability = await db.VeterinarianAvailabilities.SingleOrDefaultAsync(x => x.VeterinarianId == input.VeterinarianId && x.DayOfWeek == start.DayOfWeek);
        if (clinic is null || availability is null || end.Date != start.Date || TimeOnly.FromDateTime(start) < clinic.StartTime || TimeOnly.FromDateTime(end) > clinic.EndTime || TimeOnly.FromDateTime(start) < availability.StartTime || TimeOnly.FromDateTime(end) > availability.EndTime) throw new ClinicException("Randevunun tamamı klinik ve veteriner çalışma saatleri içinde olmalıdır.");
        var candidates = await db.Appointments.Where(x => x.VeterinarianId == input.VeterinarianId && x.Id != excludedId && x.StartTime < end && x.StartTime >= start.Date && (x.Status == AppointmentStatus.Pending || x.Status == AppointmentStatus.Approved)).ToListAsync();
        if (candidates.Any(x => start < x.StartTime.AddMinutes(x.DurationMinutes) && end > x.StartTime)) throw new ClinicException("Bu saatte başka bir randevu var.", 409);
    }
    public async Task<Appointment> Create(AppointmentInput input)
    {
        InputValidation.Check(input); await gate.Semaphore.WaitAsync();
        try
        {
            var service = await ValidateReferences(input); await ValidateTime(input, service.DurationMinutes);
            var item = new Appointment { PetId = input.PetId, ServiceId = input.ServiceId, VeterinarianId = input.VeterinarianId, StartTime = input.StartTime, DurationMinutes = service.DurationMinutes, Price = service.Price, CreatedAt = clock.Now, Status = AppointmentStatus.Pending };
            db.Add(item); await db.SaveChangesAsync(); return await Get(item.Id);
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task Update(AppointmentInput input)
    {
        InputValidation.Check(input); await gate.Semaphore.WaitAsync();
        try
        {
            var item = await Get(input.Id);
            if (item.Status != AppointmentStatus.Pending || item.StartTime <= clock.Now) throw new ClinicException("Yalnızca gelecekteki bekleyen randevular düzenlenebilir.", 409);
            var service = await ValidateReferences(input);
            var duration = item.ServiceId == input.ServiceId ? item.DurationMinutes : service.DurationMinutes;
            var price = item.ServiceId == input.ServiceId ? item.Price : service.Price;
            await ValidateTime(input, duration, item.Id);
            item.PetId = input.PetId; item.ServiceId = input.ServiceId; item.VeterinarianId = input.VeterinarianId; item.StartTime = input.StartTime; item.DurationMinutes = duration; item.Price = price;
            await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task Delete(int id)
    {
        await gate.Semaphore.WaitAsync();
        try
        {
            var item = await Get(id);
            if (!user.IsAdmin && item.Pet.OwnerId != user.Id) throw new ClinicException("Bu işlem için yetkiniz yok.", 403);
            if (item.Status != AppointmentStatus.Pending || item.StartTime <= clock.Now) throw new ClinicException("Yalnızca gelecekteki bekleyen randevular silinebilir.", 409);
            db.Remove(item); await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task<List<AvailableSlot>> Available(int serviceId, DateOnly date, int? appointmentId = null)
    {
        _ = user.Id;
        if (date < clock.Today || date > clock.Today.AddYears(1)) throw new ClinicException("Bugün ile bir yıl sonrası arasında bir tarih seçin.");
        var service = await db.Services.SingleOrDefaultAsync(x => x.Id == serviceId && x.IsActive) ?? throw new ClinicException("Hizmet bulunamadı.", 404);
        var duration = service.DurationMinutes; var price = service.Price;
        if (appointmentId is not null)
        {
            var existing = await Get(appointmentId.Value);
            if (existing.Status != AppointmentStatus.Pending) throw new ClinicException("Bu randevu düzenlenemez.", 409);
            if (existing.ServiceId == serviceId) { duration = existing.DurationMinutes; price = existing.Price; }
        }
        var clinic = await db.ClinicWorkingHours.SingleOrDefaultAsync(x => x.DayOfWeek == date.DayOfWeek);
        if (clinic is null) return [];
        var vets = await db.Veterinarians.Include(x => x.User).Include(x => x.Availabilities).Where(x => x.IsActive && x.Services.Any(s => s.Id == serviceId)).ToListAsync();
        var startDay = date.ToDateTime(TimeOnly.MinValue); var nextDay = startDay.AddDays(1);
        var busy = await db.Appointments.Where(x => x.Id != appointmentId && x.StartTime >= startDay && x.StartTime < nextDay && (x.Status == AppointmentStatus.Pending || x.Status == AppointmentStatus.Approved)).ToListAsync();
        var result = new List<AvailableSlot>();
        foreach (var vet in vets)
        {
            var hours = vet.Availabilities.SingleOrDefault(x => x.DayOfWeek == date.DayOfWeek); if (hours is null) continue;
            for (var start = startDay; start < nextDay; start = start.AddMinutes(15))
            {
                var end = start.AddMinutes(duration);
                if (start <= clock.Now || end.Date != start.Date || TimeOnly.FromDateTime(start) < clinic.StartTime || TimeOnly.FromDateTime(start) < hours.StartTime || TimeOnly.FromDateTime(end) > clinic.EndTime || TimeOnly.FromDateTime(end) > hours.EndTime) continue;
                if (busy.Any(x => x.VeterinarianId == vet.Id && start < x.StartTime.AddMinutes(x.DurationMinutes) && end > x.StartTime)) continue;
                result.Add(new AvailableSlot(vet.Id, vet.User.FullName, start, duration, price));
            }
        }
        return result.OrderBy(x => x.StartTime).ThenBy(x => x.VeterinarianName).ToList();
    }
}
