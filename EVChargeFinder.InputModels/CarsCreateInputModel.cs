
namespace EVChargeFinder.InputModels
{
    using System.ComponentModel.DataAnnotations;
    using static GCommon.EntityValidation.Car;

    public class CarsCreateInputModel : IValidatableObject
    {
        [Required]
        public string? Brand { get; set; }

        [Required]
        public string? Model { get; set; }

        [Required]
        [Range(CarSpecificationIdMinValue, CarSpecificationIdMaxValue, ErrorMessage = "Car specification ID is out of valid range.")]
        public int? CarSpecificationId { get; set; }

        [Required]
        [Range(YearMinValue, YearMaxValue, ErrorMessage = "Year is out of valid range.")]
        public int? Year { get; set; }

        [MaxLength(NicknameMaxLength)]
        public string? Nickname { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Year.HasValue && Year.Value > DateTime.Today.Year)
            {
                yield return new ValidationResult(
                    "Vehicle year cannot be in the future.",
                    [nameof(Year)]);
            }
        }

    }
}