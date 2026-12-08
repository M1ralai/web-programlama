
namespace VeterinaryClinic.Models;

public class Pet
{
    public int Id { get; set; }
    public string OwnerId { get; set; } = "";
    public ApplicationUser Owner { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Species { get; set; } = "";
    public string Breed { get; set; } = "";
    public DateOnly BirthDate { get; set; }
    public decimal Weight { get; set; }
    public List<VaccinationRecord> Vaccinations { get; set; } = [];
    public List<Appointment> Appointments { get; set; } = [];
}
