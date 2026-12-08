
namespace VeterinaryClinic.Models;

public enum AppointmentStatus { Pending, Approved, Rejected, Completed }
public class Appointment
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public AppointmentStatus Status { get; set; }
    public string ExaminationNote { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
