namespace VeterinaryClinic.Services;

public class ClinicException(string message, int statusCode = 400) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
