using System.ComponentModel.DataAnnotations;
namespace VeterinaryClinic.Services;

public static class InputValidation
{
    public static void Check(object input)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(input, new ValidationContext(input), results, true))
            throw new ClinicException(string.Join(" ", results.Select(x => x.ErrorMessage)));
    }
}
