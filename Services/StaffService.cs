using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.Models;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Services;

public class StaffService(ClinicDbContext db, UserManager<ApplicationUser> users, CurrentUser user, WriteGate gate)
{
    public Task<List<Veterinarian>> List(bool all = false, int? serviceId = null)
    {
        if (all) user.RequireAdmin();
        return db.Veterinarians.Include(x => x.User).Include(x => x.Services).Include(x => x.Specialties).Include(x => x.Availabilities)
            .Where(x => (all || x.IsActive) && (serviceId == null || x.Services.Any(s => s.Id == serviceId && s.IsActive))).OrderBy(x => x.User.FullName).ToListAsync();
    }
    public Task<List<Specialty>> Specialties() => db.Specialties.OrderBy(x => x.Name).ToListAsync();
    public async Task Save(VeterinarianInput input)
    {
        user.RequireAdmin(); InputValidation.Check(input);
        await gate.Semaphore.WaitAsync();
        try
        {
            using var transaction = await db.Database.BeginTransactionAsync();
            var services = await db.Services.Where(x => input.ServiceIds.Contains(x.Id)).ToListAsync();
            var specialties = await db.Specialties.Where(x => input.SpecialtyIds.Contains(x.Id)).ToListAsync();
            if (services.Count != input.ServiceIds.Distinct().Count() || specialties.Count != input.SpecialtyIds.Distinct().Count()) throw new ClinicException("Seçilen hizmet veya uzmanlık bulunamadı.");
            var vet = input.Id == 0 ? new Veterinarian() : (await List(true)).SingleOrDefault(x => x.Id == input.Id) ?? throw new ClinicException("Veteriner bulunamadı.", 404);
            ApplicationUser account;
            if (input.Id == 0)
            {
                if (string.IsNullOrWhiteSpace(input.Password)) throw new ClinicException("Yeni veteriner hesabı için parola gerekli.");
                account = new ApplicationUser { UserName = input.Email.Trim(), Email = input.Email.Trim(), FullName = input.FullName.Trim(), EmailConfirmed = true };
                SeedData.Check(await users.CreateAsync(account, input.Password));
                SeedData.Check(await users.AddToRoleAsync(account, "Veterinarian"));
                vet.User = account; db.Add(vet);
            }
            else
            {
                account = vet.User; account.FullName = input.FullName.Trim();
                SeedData.Check(await users.SetEmailAsync(account, input.Email.Trim()));
                SeedData.Check(await users.SetUserNameAsync(account, input.Email.Trim()));
                if (!string.IsNullOrWhiteSpace(input.Password))
                {
                    var token = await users.GeneratePasswordResetTokenAsync(account);
                    SeedData.Check(await users.ResetPasswordAsync(account, token, input.Password));
                }
            }
            vet.Description = input.Description?.Trim() ?? ""; vet.IsActive = input.IsActive; vet.Services = services; vet.Specialties = specialties;
            await db.SaveChangesAsync(); await transaction.CommitAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task Delete(int id)
    {
        user.RequireAdmin(); await gate.Semaphore.WaitAsync();
        try
        {
            var vet = await db.Veterinarians.FindAsync(id) ?? throw new ClinicException("Veteriner bulunamadı.", 404);
            vet.IsActive = false; await db.SaveChangesAsync();
            var account = await users.FindByIdAsync(vet.UserId);
            if (account is not null) SeedData.Check(await users.UpdateSecurityStampAsync(account));
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task SaveSpecialty(SpecialtyInput input)
    {
        user.RequireAdmin(); InputValidation.Check(input);
        var name = input.Name.Trim();
        if (await db.Specialties.AnyAsync(x => x.Name == name && x.Id != input.Id)) throw new ClinicException("Bu uzmanlık zaten kayıtlı.", 409);
        var specialty = input.Id == 0 ? new Specialty() : await db.Specialties.FindAsync(input.Id) ?? throw new ClinicException("Uzmanlık bulunamadı.", 404);
        specialty.Name = name; if (input.Id == 0) db.Add(specialty); await db.SaveChangesAsync();
    }
    public async Task DeleteSpecialty(int id)
    {
        user.RequireAdmin();
        var item = await db.Specialties.Include(x => x.Veterinarians).SingleOrDefaultAsync(x => x.Id == id) ?? throw new ClinicException("Uzmanlık bulunamadı.", 404);
        if (item.Veterinarians.Count != 0) throw new ClinicException("Bu uzmanlık veterinerlere atanmış; önce atamaları kaldırın.", 409);
        db.Remove(item); await db.SaveChangesAsync();
    }
    public async Task SaveAvailability(AvailabilityInput input)
    {
        user.RequireAdmin(); InputValidation.Check(input); await gate.Semaphore.WaitAsync();
        try
        {
            if (!await db.Veterinarians.AnyAsync(x => x.Id == input.VeterinarianId)) throw new ClinicException("Veteriner bulunamadı.", 404);
            var hours = await db.ClinicWorkingHours.SingleOrDefaultAsync(x => x.DayOfWeek == input.DayOfWeek);
            if (!input.Closed && (hours is null || input.StartTime < hours.StartTime || input.EndTime > hours.EndTime)) throw new ClinicException("Müsaitlik klinik çalışma saatleri içinde olmalıdır.");
            var appointments = await db.Appointments.Where(x => x.VeterinarianId == input.VeterinarianId && (x.Status == AppointmentStatus.Pending || x.Status == AppointmentStatus.Approved)).ToListAsync();
            if (appointments.Any(x => x.StartTime.DayOfWeek == input.DayOfWeek && (input.Closed || TimeOnly.FromDateTime(x.StartTime) < input.StartTime || TimeOnly.FromDateTime(x.StartTime.AddMinutes(x.DurationMinutes)) > input.EndTime))) throw new ClinicException("Bu aralıkta aktif randevu bulunuyor.", 409);
            var item = await db.VeterinarianAvailabilities.SingleOrDefaultAsync(x => x.VeterinarianId == input.VeterinarianId && x.DayOfWeek == input.DayOfWeek);
            if (input.Closed) { if (item is not null) db.Remove(item); }
            else
            {
                if (item is null) { item = new VeterinarianAvailability { VeterinarianId = input.VeterinarianId, DayOfWeek = input.DayOfWeek }; db.Add(item); }
                item.StartTime = input.StartTime; item.EndTime = input.EndTime;
            }
            await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
}
