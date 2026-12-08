using VeterinaryClinic.Models;
namespace VeterinaryClinic.Services;

public partial class AppointmentService
{
    public async Task Transition(int id, AppointmentStatus target, string? note)
    {
        await gate.Semaphore.WaitAsync();
        try
        {
            var item = await Get(id);
            if (!user.IsAdmin && (!user.IsVeterinarian || item.Veterinarian.UserId != user.Id || !item.Veterinarian.IsActive)) throw new ClinicException("Bu randevuyu yönetme yetkiniz yok.", 403);
            var valid = (item.Status == AppointmentStatus.Pending && (target == AppointmentStatus.Approved || target == AppointmentStatus.Rejected)) || (item.Status == AppointmentStatus.Approved && target == AppointmentStatus.Completed);
            if (!valid) throw new ClinicException("Bu durum değişikliğine izin verilmiyor.", 409);
            if (target == AppointmentStatus.Completed)
            {
                if (item.StartTime > clock.Now) throw new ClinicException("Başlamamış bir randevu tamamlanamaz.", 409);
                if (string.IsNullOrWhiteSpace(note) || note.Length > 4000) throw new ClinicException("1–4000 karakterlik muayene notu gerekli.");
                item.ExaminationNote = note.Trim();
            }
            item.Status = target; await db.SaveChangesAsync();
        }
        finally { gate.Semaphore.Release(); }
    }
}
