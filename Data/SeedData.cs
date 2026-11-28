using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Models;
namespace VeterinaryClinic.Data;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        await db.Database.MigrateAsync();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var name in new[] { "Admin", "Veterinarian", "Member" })
            if (!await roles.RoleExistsAsync(name)) Check(await roles.CreateAsync(new IdentityRole(name)));
        if (!await db.Clinics.AnyAsync())
        {
            db.Clinics.Add(new Clinic { Name = "Veteriner Kliniği", WorkingHours = Enumerable.Range(1, 6).Select(day => new ClinicWorkingHour { DayOfWeek = (DayOfWeek)day, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(18, 0) }).ToList() });
            await db.SaveChangesAsync();
        }
        var email = configuration["Seed:AdminEmail"];
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        if (await users.FindByEmailAsync(email) is not null) return;
        var admin = new ApplicationUser { UserName = email, Email = email, FullName = "Klinik Yöneticisi", EmailConfirmed = true };
        // Ödevin kısa parolası yalnızca ilk admin kurulumunda kabul edilir.
        admin.PasswordHash = users.PasswordHasher.HashPassword(admin, password);
        Check(await users.CreateAsync(admin));
        Check(await users.AddToRoleAsync(admin, "Admin"));
    }
    public static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new Services.ClinicException(string.Join(" ", result.Errors.Select(x => x.Description)));
    }
}
