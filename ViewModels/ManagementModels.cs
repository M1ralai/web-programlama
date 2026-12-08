using System.ComponentModel.DataAnnotations;
namespace VeterinaryClinic.ViewModels;

public class ClinicInput
{
    [Required, StringLength(120), Display(Name = "Klinik adı")] public string Name { get; set; } = "";
    [Required, StringLength(500), Display(Name = "Adres")] public string Address { get; set; } = "";
    [Required, Phone, Display(Name = "Telefon")] public string Phone { get; set; } = "";
}
public class HoursInput : IValidatableObject
{
    [EnumDataType(typeof(DayOfWeek)), Display(Name = "Gün")] public DayOfWeek DayOfWeek { get; set; }
    [DataType(DataType.Time), Display(Name = "Başlangıç")] public TimeOnly StartTime { get; set; } = new(9, 0);
    [DataType(DataType.Time), Display(Name = "Bitiş")] public TimeOnly EndTime { get; set; } = new(18, 0);
    [Display(Name = "Bu gün kapalı")] public bool Closed { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!Closed && StartTime >= EndTime) yield return new ValidationResult("Bitiş saati başlangıçtan sonra olmalıdır.");
    }
}
public class ServiceInput
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name = "Hizmet adı")] public string Name { get; set; } = "";
    [StringLength(1000), Display(Name = "Açıklama")] public string? Description { get; set; } = "";
    [Range(1, 480), Display(Name = "Süre (dakika)")] public int DurationMinutes { get; set; } = 30;
    [Range(typeof(decimal), "0", "1000000"), Display(Name = "Ücret (TL)")] public decimal Price { get; set; }
    [Display(Name = "Aktif")] public bool IsActive { get; set; } = true;
}
