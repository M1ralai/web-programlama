
namespace VeterinaryClinic.Models;

public class Veterinarian
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<Service> Services { get; set; } = [];
    public List<Specialty> Specialties { get; set; } = [];
    public List<VeterinarianAvailability> Availabilities { get; set; } = [];
}
