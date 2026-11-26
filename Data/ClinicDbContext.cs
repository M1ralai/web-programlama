using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Models;

namespace VeterinaryClinic.Data;

public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<ClinicWorkingHour> ClinicWorkingHours => Set<ClinicWorkingHour>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<VeterinarianAvailability> VeterinarianAvailabilities => Set<VeterinarianAvailability>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<VaccinationRecord> VaccinationRecords => Set<VaccinationRecord>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Veterinarian>().HasIndex(x => x.UserId).IsUnique();
        builder.Entity<Veterinarian>().HasMany(x => x.Services).WithMany(x => x.Veterinarians);
        builder.Entity<Veterinarian>().HasMany(x => x.Specialties).WithMany(x => x.Veterinarians);
        builder.Entity<ClinicWorkingHour>().HasIndex(x => new { x.ClinicId, x.DayOfWeek }).IsUnique();
        builder.Entity<VeterinarianAvailability>().HasIndex(x => new { x.VeterinarianId, x.DayOfWeek }).IsUnique();
        builder.Entity<Specialty>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<Appointment>().HasIndex(x => new { x.VeterinarianId, x.StartTime, x.Status });
        builder.Entity<Appointment>().HasIndex(x => new { x.PetId, x.StartTime });
        builder.Entity<Service>().Property(x => x.Price).HasConversion(v => (long)(v * 100), v => v / 100m);
        builder.Entity<Appointment>().Property(x => x.Price).HasConversion(v => (long)(v * 100), v => v / 100m);
        foreach (var entity in builder.Model.GetEntityTypes())
            foreach (var foreignKey in entity.GetForeignKeys())
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
