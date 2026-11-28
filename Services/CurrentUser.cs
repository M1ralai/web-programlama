using System.Security.Claims;
namespace VeterinaryClinic.Services;

public class CurrentUser(IHttpContextAccessor accessor)
{
    public ClaimsPrincipal Principal => accessor.HttpContext?.User ?? new ClaimsPrincipal();
    public string Id => Principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new ClinicException("Giriş yapmalısınız.", 401);
    public bool IsAdmin => Principal.IsInRole("Admin");
    public bool IsVeterinarian => Principal.IsInRole("Veterinarian");
    public void RequireAdmin() { if (!IsAdmin) throw new ClinicException("Bu işlem için yetkiniz yok.", 403); }
}
