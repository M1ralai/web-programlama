using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.Models;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Controllers.Api;

[ApiController, Route("api/auth")]
public class AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ClinicDbContext db) : ControllerBase
{
    [HttpPost("token"), AllowAnonymous, IgnoreAntiforgeryToken]
    public async Task<IActionResult> Token(LoginInput input)
    {
        var user = await users.FindByEmailAsync(input.Email.Trim());
        if (user is null || await db.Veterinarians.AnyAsync(x => x.UserId == user.Id && !x.IsActive)) return Unauthorized(new { error = "E-posta veya parola hatalı." });
        var result = await signIn.CheckPasswordSignInAsync(user, input.Password, lockoutOnFailure: true);
        if (!result.Succeeded) return Unauthorized(new { error = "E-posta veya parola hatalı." });
        return SignIn(await signIn.CreateUserPrincipalAsync(user), IdentityConstants.BearerScheme);
    }
}
