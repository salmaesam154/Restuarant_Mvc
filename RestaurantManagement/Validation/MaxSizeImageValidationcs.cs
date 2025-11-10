using Humanizer.Localisation;
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Validation
{
    public class MaxSizeImageValidationcs:ValidationAttribute
    {
        public int MaxSizeImage { get; set; }
        public MaxSizeImageValidationcs(int max)
        {
            MaxSizeImage = max;
            
        }
        public string GetErrorMessage() =>
       $"The image Size is too large:  {MaxSizeImage}.";

        protected override ValidationResult? IsValid(
            object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                if (file.Length > MaxSizeImage)
                {
                    return new ValidationResult($"Maximum allowed file size is {MaxSizeImage / (1024 * 1024)} MB.");
                }
            }

            return ValidationResult.Success;
        



    }
    }
}
