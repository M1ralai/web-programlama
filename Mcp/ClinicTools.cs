using System.ComponentModel;
using System.Globalization;
using System.Text.Json;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using VeterinaryClinic.Services;
using VeterinaryClinic.ViewModels;
namespace VeterinaryClinic.Mcp;

[McpServerToolType]
public class ClinicTools(AppointmentService appointments, PetService pets, PatientQueryService patients, CurrentUser user)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static async Task<CallToolResult> Execute(Func<Task<object>> action)
    {
        try { return new CallToolResult { Content = [new TextContentBlock { Text = JsonSerializer.Serialize(await action(), JsonOptions) }] }; }
        catch (ClinicException ex) { return new CallToolResult { IsError = true, Content = [new TextContentBlock { Text = ex.Message }] }; }
    }
    [McpServerTool(Name = "uygun_saatler", ReadOnly = true), Description("Hizmeti sunan veterinerlerin uygun randevu saatlerini Türkiye yerel saatiyle getirir.")]
    public Task<CallToolResult> Available([Description("Hizmet numarası")] int hizmetId, [Description("yyyy-MM-dd biçiminde tarih")] string tarih) => Execute(async () =>
    {
        if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) throw new ClinicException("Tarih yyyy-MM-dd biçiminde olmalıdır.");
        return await appointments.Available(hizmetId, date);
    });
    [McpServerTool(Name = "asi_takvimi", ReadOnly = true), Description("Kendi hayvanınızın geçmiş ve yaklaşan aşılarını getirir. Aynı isimli hayvanlarda dönen kimlikle tekrar çağırın.")]
    public Task<CallToolResult> Vaccinations(string hayvanAdi, int? hayvanId = null) => Execute(async () =>
    {
        if (string.IsNullOrWhiteSpace(hayvanAdi)) throw new ClinicException("Hayvan adı gerekli.");
        var owned = (await pets.List()).Where(x => x.OwnerId == user.Id && string.Equals(x.Name, hayvanAdi.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        if (hayvanId is not null) owned = owned.Where(x => x.Id == hayvanId).ToList();
        if (owned.Count == 0) throw new ClinicException("Bu isimde hayvanınız bulunamadı.", 404);
        if (owned.Count > 1) return new { message = "Aynı isimde birden fazla hayvan var. hayvanId ile tekrar çağırın.", pets = owned.Select(x => new { hayvanId = x.Id, x.Name, x.Species, x.BirthDate }) };
        return await patients.Vaccinations(owned[0].Id);
    });
    [McpServerTool(Name = "randevu_olustur", ReadOnly = false, Destructive = false), Description("Kendi hayvanınız için gerçek bir bekleyen randevu oluşturur. Saat Türkiye yerel saatidir.")]
    public Task<CallToolResult> Create(int hayvanId, int hizmetId, int veterinerId, [Description("yyyy-MM-ddTHH:mm biçiminde Türkiye saati")] string tarihSaat) => Execute(async () =>
    {
        if (!DateTime.TryParseExact(tarihSaat, ["yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var start)) throw new ClinicException("Tarih ve saat yyyy-MM-ddTHH:mm biçiminde olmalıdır.");
        return AppointmentService.ToDto(await appointments.Create(new AppointmentInput { PetId = hayvanId, ServiceId = hizmetId, VeterinarianId = veterinerId, StartTime = start }));
    });
}
