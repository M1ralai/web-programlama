namespace VeterinaryClinic.DTOs;

public record VeterinarianDto(int Id, string Name, string Description, List<string> Specialties, List<ServiceDto> Services);
public record ServiceDto(int Id, string Name, int DurationMinutes, decimal Price);
public record VaccinationDto(int Id, string VaccineName, DateOnly VaccinationDate, DateOnly? NextDoseDate);
public record VaccinationScheduleDto(int PetId, string PetName, List<VaccinationDto> History, List<VaccinationDto> Upcoming, List<VaccinationDto> Overdue);
public record ServiceReportDto(int ServiceId, string ServiceName, int AppointmentCount, int CompletedCount, decimal Revenue);
