
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Validators;

public class IsValidSizeFile(
    int maxSize,
    bool isList = false) : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        if (maxSize <= 0)
            return new ValidationResult("Invalid maximum file size.");

        if (isList)
        {
            if (value is not IEnumerable<IFormFile> files)
                return new ValidationResult("Invalid file collection.");

            int i = 0;

            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                    return new ValidationResult($"File {i} is empty.");

                if (file.Length > maxSize)
                {
                    return new ValidationResult(
                        $"Size of file {i} exceeds {maxSize} bytes.");
                }

                i++;
            }

            return ValidationResult.Success;
        }

        if (value is not IFormFile singleFile)
            return new ValidationResult("Invalid file.");

        if (singleFile.Length == 0)
            return new ValidationResult("File is empty.");

        return singleFile.Length <= maxSize
            ? ValidationResult.Success
            : new ValidationResult(
                $"File size exceeds {maxSize} bytes.");
    }
}
