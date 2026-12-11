namespace EVChargeFinder.InputModels.StationReports
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Http;
    using Data.DbModels.Enums;
    using static GCommon.EntityValidation.StationReport;
    using ReportTypeEnum = EVChargeFinder.Data.DbModels.Enums.ReportType;

    public class StationReportsCreateInputModel : IValidatableObject
    {
        [Range(ChargingStationIdMinValue, ChargingStationIdMaxValue,
            ErrorMessage = "Please select a charging station.")]
        public int ChargingStationId { get; set; }

        [Range(ConnectorIdMinValue, ConnectorIdMaxValue, ErrorMessage = "Please select a valid connector.")]
        public int? ConnectorId { get; set; }

        [Required(ErrorMessage = "Please select a report type.")]
        [EnumDataType(typeof(ReportType))]
        public ReportType? ReportType { get; set; }

        [MaxLength(DescriptionMaxLength)]
        public string? Description { get; set; }

        [Display(Name = "Photo")]
        [MaxLength(PhotoPathMaxLength, ErrorMessage = "Photo path cannot exceed 500 characters.")]
        public IFormFile? Photo { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ReportType == ReportTypeEnum.ChargingProblem && !ConnectorId.HasValue)
            {
                yield return new ValidationResult(
                    "Please select a connector for this report type.",
                    new[] { nameof(ConnectorId) });
            }

            if (Photo != null)
            {
                const long maxFileSize = 10 * 1024 * 1024;

                string[] allowedExtensions =
                {
                    ".jpg",
                    ".jpeg",
                    ".png",
                    ".webp"
                };

                if (Photo.Length == 0 || Photo.Length > maxFileSize)
                {
                    yield return new ValidationResult(
                        "Photo must be between 1 byte and 10 MB.",
                        new[] { nameof(Photo) });
                }

                string extension = Path.GetExtension(Photo.FileName);

                if (!allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                {
                    yield return new ValidationResult(
                        "Only JPG, PNG and WebP images are allowed.",
                        new[] { nameof(Photo) });
                }
            }
        }
    }
}