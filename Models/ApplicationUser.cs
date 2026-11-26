using Microsoft.AspNetCore.Identity;
namespace VeterinaryClinic.Models;

public class ApplicationUser : IdentityUser { public string FullName { get; set; } = ""; }
