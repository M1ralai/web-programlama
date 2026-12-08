using System.ComponentModel.DataAnnotations;
namespace VeterinaryClinic.ViewModels;

public class VeterinarianInput
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name = "Ad soyad")] public string FullName { get; set; } = "";
    [Required, EmailAddress, Display(Name = "E-posta")] public string Email { get; set; } = "";
    [DataType(DataType.Password), Display(Name = "Yeni parola (düzenlerken boş bırakılabilir)")] public string? Password { get; set; }
    [StringLength(2000), Display(Name = "Açıklama")] public string? Description { get; set; } = "";
    [Display(Name = "Aktif")] public bool IsActive { get; set; } = true;
    public List<int> ServiceIds { get; set; } = [];
    public List<int> SpecialtyIds { get; set; } = [];
}
public class SpecialtyInput
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name = "Uzmanlık adı")] public string Name { get; set; } = "";
}
public class AvailabilityInput : HoursInput { public int VeterinarianId { get; set; } }
