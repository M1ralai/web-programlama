using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.Models;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Services;

public class AccountService(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ClinicDbContext db)
{
    public async Task Register(RegisterInput input)
    {
        InputValidation.Check(input);
        using var transaction = await db.Database.BeginTransactionAsync();
        var user = new ApplicationUser { UserName = input.Email.Trim(), Email = input.Email.Trim(), FullName = input.FullName.Trim() };
        SeedData.Check(await users.CreateAsync(user, input.Password));
        SeedData.Check(await users.AddToRoleAsync(user, "Member"));
        await transaction.CommitAsync();
        await signIn.SignInAsync(user, false);
    }
    public async Task Login(LoginInput input)
    {
        InputValidation.Check(input);
        if (await db.Veterinarians.AnyAsync(x => x.User.Email == input.Email.Trim() && !x.IsActive)) throw new ClinicException("E-posta veya parola hatalı.");
        var result = await signIn.PasswordSignInAsync(input.Email.Trim(), input.Password, false, lockoutOnFailure: true);
        if (!result.Succeeded) throw new ClinicException("E-posta veya parola hatalı. Çok sayıda denemeden sonra birkaç dakika bekleyin.");
    }
    public Task Logout() => signIn.SignOutAsync();
}
