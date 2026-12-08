
namespace VeterinaryClinic.Models;

public class VaccinationRecord
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
    public string VaccineName { get; set; } = "";
    public DateOnly VaccinationDate { get; set; }
    public DateOnly? NextDoseDate { get; set; }
}
