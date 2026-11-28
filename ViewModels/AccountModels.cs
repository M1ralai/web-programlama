using System.ComponentModel.DataAnnotations;
namespace VeterinaryClinic.ViewModels;

public class LoginInput
{
    [Required, EmailAddress, Display(Name = "E-posta")] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password), Display(Name = "Parola")] public string Password { get; set; } = "";
}
public class RegisterInput : LoginInput
{
    [Required, StringLength(100), Display(Name = "Ad soyad")] public string FullName { get; set; } = "";
    [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor."), DataType(DataType.Password), Display(Name = "Parola tekrar")] public string ConfirmPassword { get; set; } = "";
}
