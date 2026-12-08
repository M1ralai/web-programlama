using System.ComponentModel.DataAnnotations;
namespace VeterinaryClinic.ViewModels;

public class PetInput
{
    public int Id { get; set; }
    public string? OwnerId { get; set; }
    [Required, StringLength(80), Display(Name = "Adı")] public string Name { get; set; } = "";
    [Required, StringLength(80), Display(Name = "Türü")] public string Species { get; set; } = "";
    [StringLength(80), Display(Name = "Cinsi")] public string? Breed { get; set; } = "";
    [DataType(DataType.Date), Display(Name = "Doğum tarihi")] public DateOnly BirthDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Range(typeof(decimal), "0.01", "10000", ParseLimitsInInvariantCulture = true), Display(Name = "Kilo (kg)")] public decimal Weight { get; set; }
}
public class VaccinationInput
{
    public int Id { get; set; }
    public int PetId { get; set; }
    [Required, StringLength(120), Display(Name = "Aşı adı")] public string VaccineName { get; set; } = "";
    [DataType(DataType.Date), Display(Name = "Uygulama tarihi")] public DateOnly VaccinationDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [DataType(DataType.Date), Display(Name = "Sonraki doz tarihi")] public DateOnly? NextDoseDate { get; set; }
}
