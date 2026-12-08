namespace VeterinaryClinic.DTOs;

public record AvailableSlot(int VeterinarianId, string VeterinarianName, DateTime StartTime, int DurationMinutes, decimal Price);
public record AppointmentDto(int Id, int PetId, string PetName, int VeterinarianId, string VeterinarianName, string ServiceName, DateTime StartTime, int DurationMinutes, decimal Price, string Status, string ExaminationNote);
