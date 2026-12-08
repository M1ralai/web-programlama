
namespace VeterinaryClinic.Models;

public class Clinic
{
    public int Id { get; set; }
    public string Name { get; set; } = "Veteriner Kliniği";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public List<ClinicWorkingHour> WorkingHours { get; set; } = [];
}
