using System.ComponentModel.DataAnnotations;
namespace VeterinaryClinic.ViewModels;

public class AppointmentInput
{
    public int Id { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Hayvan")] public int PetId { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Hizmet")] public int ServiceId { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Veteriner")] public int VeterinarianId { get; set; }
    [Display(Name = "Randevu tarihi ve saati")] public DateTime StartTime { get; set; }
}
