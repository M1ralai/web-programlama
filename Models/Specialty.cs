
namespace VeterinaryClinic.Models;

public class Specialty
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Veterinarian> Veterinarians { get; set; } = [];
}
