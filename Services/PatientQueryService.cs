using VeterinaryClinic.DTOs;
namespace VeterinaryClinic.Services;

public class PatientQueryService(PetService pets, ClinicClock clock)
{
    public async Task<VaccinationScheduleDto> Vaccinations(int id)
    {
        var pet = await pets.Get(id);
        var records = pet.Vaccinations.Select(x => new VaccinationDto(x.Id, x.VaccineName, x.VaccinationDate, x.NextDoseDate)).ToList();
        return new(pet.Id, pet.Name, records.OrderByDescending(x => x.VaccinationDate).ToList(), records.Where(x => x.NextDoseDate >= clock.Today).OrderBy(x => x.NextDoseDate).ToList(), records.Where(x => x.NextDoseDate < clock.Today).OrderBy(x => x.NextDoseDate).ToList());
    }
}
