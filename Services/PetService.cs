using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.Models;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Services;

public class PetService(ClinicDbContext db, CurrentUser user, ClinicClock clock, WriteGate gate)
{
    private IQueryable<Pet> Visible()
    {
        var id = user.Id;
        return db.Pets.Where(x => user.IsAdmin || x.OwnerId == id || (user.IsVeterinarian && x.Appointments.Any(a => a.Veterinarian.UserId == id && a.Veterinarian.IsActive && (a.Status == AppointmentStatus.Approved || a.Status == AppointmentStatus.Completed))));
    }
    public Task<List<Pet>> List() => Visible().Include(x => x.Owner).OrderBy(x => x.Name).ToListAsync();
    public async Task<Pet> Get(int id) => await Visible().Include(x => x.Owner).Include(x => x.Vaccinations).SingleOrDefaultAsync(x => x.Id == id) ?? throw new ClinicException("Hasta bulunamadı.", 404);
    public async Task<List<ApplicationUser>> Owners()
    {
        user.RequireAdmin();
        return await (from account in db.Users join ur in db.UserRoles on account.Id equals ur.UserId join role in db.Roles on ur.RoleId equals role.Id where role.Name == "Member" orderby account.FullName select account).ToListAsync();
    }
    public async Task<int> Save(PetInput input)
    {
        InputValidation.Check(input);
        if (input.BirthDate > clock.Today || input.BirthDate < new DateOnly(1900, 1, 1)) throw new ClinicException("Doğum tarihini kontrol edin.");
        if (user.IsVeterinarian && !user.IsAdmin) throw new ClinicException("Hasta bilgilerini yalnızca sahibi veya yönetici düzenleyebilir.", 403);
        var pet = input.Id == 0 ? new Pet { OwnerId = user.Id } : await Get(input.Id);
        if (input.Id == 0 && user.IsAdmin)
        {
            if (!(await Owners()).Any(x => x.Id == input.OwnerId)) throw new ClinicException("Geçerli bir hasta sahibi seçin.");
            pet.OwnerId = input.OwnerId!;
        }
        pet.Name = input.Name.Trim(); pet.Species = input.Species.Trim(); pet.Breed = input.Breed?.Trim() ?? ""; pet.BirthDate = input.BirthDate; pet.Weight = input.Weight;
        if (input.Id == 0) db.Add(pet); await db.SaveChangesAsync(); return pet.Id;
    }
    public async Task Delete(int id)
    {
        if (user.IsVeterinarian && !user.IsAdmin) throw new ClinicException("Bu işlem için yetkiniz yok.", 403);
        await gate.Semaphore.WaitAsync();
        try
        {
            var pet = await Get(id);
            if (pet.Vaccinations.Count > 0 || await db.Appointments.AnyAsync(x => x.PetId == id)) throw new ClinicException("Aşı veya randevu geçmişi bulunan hasta silinemez.", 409);
            db.Remove(pet); await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
    public async Task SaveVaccination(VaccinationInput input)
    {
        InputValidation.Check(input);
        if (!user.IsAdmin && !user.IsVeterinarian) throw new ClinicException("Aşı kaydını veteriner veya yönetici düzenleyebilir.", 403);
        var pet = await Get(input.PetId);
        if (input.VaccinationDate > clock.Today || input.VaccinationDate < pet.BirthDate || input.NextDoseDate < input.VaccinationDate) throw new ClinicException("Aşı tarihi doğumdan sonra ve en geç bugün olmalı; sonraki doz önceki aşıdan önce olamaz.");
        var item = input.Id == 0 ? new VaccinationRecord { PetId = input.PetId } : pet.Vaccinations.SingleOrDefault(x => x.Id == input.Id) ?? throw new ClinicException("Aşı bulunamadı.", 404);
        item.VaccineName = input.VaccineName.Trim(); item.VaccinationDate = input.VaccinationDate; item.NextDoseDate = input.NextDoseDate;
        if (input.Id == 0) db.Add(item); await db.SaveChangesAsync();
    }
    public async Task DeleteVaccination(int petId, int id)
    {
        if (!user.IsAdmin && !user.IsVeterinarian) throw new ClinicException("Bu işlem için yetkiniz yok.", 403);
        var pet = await Get(petId); var item = pet.Vaccinations.SingleOrDefault(x => x.Id == id) ?? throw new ClinicException("Aşı bulunamadı.", 404);
        db.Remove(item); await db.SaveChangesAsync();
    }
}
