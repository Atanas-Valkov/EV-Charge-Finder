namespace EVChargeFinder.Services.Core
{
    using Data;
    using Data.DbModels;
    using Data.DbModels.Enums;
    using InputModels.StationReports;
    using Interfaces;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore;
    using ViewModels.StationReports;
    using Rules;
   
    public class StationReportsService : IStationReportsService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IWebHostEnvironment _environment;
        private const long MaxPhotoSize = 10 * 1024 * 1024;

        public StationReportsService(ApplicationDbContext dbContext, IWebHostEnvironment environment)
        {
            _dbContext = dbContext;
            _environment = environment;
        }

        public async Task<IEnumerable<SelectListItem>> GetChargingStationsAsync()
        {
            List<SelectListItem> chargingStations = await _dbContext.ChargingStations
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ThenBy(s => s.Address)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Name} - {s.Address}"
                })
                .ToListAsync();

            return chargingStations;
        }

        public async Task<IEnumerable<SelectListItem>> GetConnectorsAsync(int chargingStationId)
        {
            List<SelectListItem> connectors = await _dbContext.Connectors
                .AsNoTracking()
                .Where(c => c.ChargingStationId == chargingStationId)
                .OrderBy(c => c.ConnectorNumber)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"Connector {c.ConnectorNumber} - " +
                           $"{c.ConnectorType} - " +
                           $"{c.PowerKw:0.##} kW"
                })
                .ToListAsync();

            return connectors;
        }

        public async Task<Dictionary<string, string>> CreateAsync(StationReportsCreateInputModel inputModel,
            string currentUserId)
        {
            ArgumentNullException.ThrowIfNull(inputModel);
            ArgumentException.ThrowIfNullOrWhiteSpace(currentUserId);

            Dictionary<string, string> validationErrors = new Dictionary<string, string>();

            bool stationExists = await _dbContext.ChargingStations
                .AnyAsync(s => s.Id == inputModel.ChargingStationId);

            if (!stationExists)
            {
                validationErrors[nameof(inputModel.ChargingStationId)] =
                    "The selected charging station does not exist.";
            }

            if (!inputModel.ReportType.HasValue || !Enum.IsDefined(inputModel.ReportType.Value))
            {
                validationErrors[nameof(inputModel.ReportType)] = "Please select a valid report type.";
            }

            if (inputModel.ReportType == ReportType.ChargingProblem && !inputModel.ConnectorId.HasValue)
            {
                validationErrors[nameof(inputModel.ConnectorId)] = "Please select a connector for this report type.";
            }

            if (inputModel.ConnectorId.HasValue)
            {
                bool connectorExists = await _dbContext.Connectors
                    .AnyAsync(c =>
                        c.Id == inputModel.ConnectorId.Value && c.ChargingStationId == inputModel.ChargingStationId);

                if (!connectorExists)
                {
                    validationErrors[nameof(inputModel.ConnectorId)] =
                        "The selected connector does not belong to this charging station.";
                }
            }

            if (inputModel.Description?.Length > GCommon.EntityValidation.StationReport.DescriptionMaxLength)
            {
                validationErrors[nameof(inputModel.Description)] = "The description is too long.";
            }

            if (inputModel.Photo != null && (inputModel.Photo.Length == 0 || inputModel.Photo.Length > MaxPhotoSize))
            {
                validationErrors[nameof(inputModel.Photo)] = "Photo must be between 1 byte and 10 MB.";
            }

            if (validationErrors.Count > 0)
            {
                return validationErrors;
            }

            string? photoPath = null;
            string? physicalPhotoPath = null;

            if (inputModel.Photo != null)
            {
                IFormFile photo = inputModel.Photo;

                string extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

                if (extension != ".jpg" &&
                    extension != ".jpeg" &&
                    extension != ".png" &&
                    extension != ".webp")
                {
                    validationErrors[nameof(inputModel.Photo)] =
                        "Only JPG, PNG and WebP images are allowed.";

                    return validationErrors;
                }

                await using Stream inputStream = photo.OpenReadStream();

                byte[] header = new byte[12];
                int totalRead = 0;

                while (totalRead < header.Length)
                {
                    int bytesRead = await inputStream.ReadAsync(header.AsMemory(totalRead, header.Length - totalRead));

                    if (bytesRead == 0)
                    {
                        break;
                    }

                    totalRead += bytesRead;
                }

                if (!IsValidImageSignature(header, totalRead, extension))
                {
                    validationErrors[nameof(inputModel.Photo)] = "The uploaded file is not a valid supported image.";

                    return validationErrors;
                }

                string webRootPath = _environment.WebRootPath;

                if (string.IsNullOrWhiteSpace(webRootPath))
                {
                    throw new InvalidOperationException("Web root directory is not configured.");
                }

                string uploadDirectory = Path.Combine(webRootPath, "uploads", "station-reports");

                Directory.CreateDirectory(uploadDirectory);

                string fileName = $"{Guid.NewGuid():N}{extension}";

                physicalPhotoPath = Path.Combine(uploadDirectory, fileName);

                photoPath = $"/uploads/station-reports/{fileName}";

                try
                {
                    await using FileStream outputStream = new FileStream(physicalPhotoPath, FileMode.CreateNew,
                        FileAccess.Write, FileShare.None);

                    await outputStream.WriteAsync(header.AsMemory(0, totalRead));

                    await inputStream.CopyToAsync(outputStream);
                }
                catch
                {
                    if (File.Exists(physicalPhotoPath))
                    {
                        File.Delete(physicalPhotoPath);
                    }

                    throw;
                }
            }

            DateTime utcNow = DateTime.UtcNow;

            StationReport stationReport = new StationReport
            {
                ChargingStationId = inputModel.ChargingStationId,
                ConnectorId = inputModel.ConnectorId,
                ReportType = inputModel.ReportType!.Value,
                Description = inputModel.Description,
                PhotoPath = photoPath,
                UserId = currentUserId,
                Status = ReportStatus.Active,
                CreatedAt = utcNow,
                ExpiresAt = utcNow.Add(ReportExpirationRules.GetDuration(inputModel.ReportType.Value))
            };

            try
            {
                await _dbContext.StationReports.AddAsync(stationReport);
                await _dbContext.SaveChangesAsync();
            }
            catch
            {
                if (physicalPhotoPath != null &&
                    File.Exists(physicalPhotoPath))
                {
                    File.Delete(physicalPhotoPath);
                }

                throw;
            }

            return validationErrors;
        }



        public async Task<StationReportsDetailsViewModel?> GetDetailsAsync( int id, string? currentUserId)
        {
            if (id <= 0)
            {
                return null;
            }

            StationReportsDetailsViewModel? report = await _dbContext.StationReports
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new StationReportsDetailsViewModel
                {
                    Id = r.Id,

                    ChargingStationId = r.ChargingStationId,
                    StationName = r.ChargingStation.Name,
                    StationAddress = r.ChargingStation.Address,
                    OperatorName = r.ChargingStation.Operator.Name,

                    ConnectorId = r.ConnectorId,
                    ConnectorName = r.Connector != null
                        ? $"Connector {r.Connector.ConnectorNumber} - " +
                          $"{r.Connector.ConnectorType} - " +
                          $"{r.Connector.PowerKw:0.##} kW"
                        : null,

                    ReportType = r.ReportType,
                    Status = r.Status,
                    Description = r.Description,
                    PhotoPath = r.PhotoPath,

                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt,
                    ExpiresAt = r.ExpiresAt,
                    ResolvedAt = r.ResolvedAt,

                    ReportedBy = r.User.UserName ?? "Unknown"
                })
                .FirstOrDefaultAsync();

            if (report == null)
            {
                return null;
            }

            report.StillAnIssueVotes = await _dbContext.ReportVotes
                .AsNoTracking()
                .CountAsync(vote =>
                    vote.StationReportId == id &&
                    vote.VoteType == VoteType.StillAnIssue);

            report.NoLongerAnIssueVotes = await _dbContext.ReportVotes
                .AsNoTracking()
                .CountAsync(vote => vote.StationReportId == id && vote.VoteType == VoteType.NoLongerAnIssue);

            if (!string.IsNullOrWhiteSpace(currentUserId))
            {
                report.CurrentUserVote = await _dbContext.ReportVotes
                    .AsNoTracking()
                    .Where(v => v.StationReportId == id && v.UserId == currentUserId)
                    .Select(v => (VoteType?)v.VoteType)
                    .FirstOrDefaultAsync();
            }

            return report;
        }


        public async Task<StationReportsIndexViewModel> GetIndexAsync( StationReportsIndexInputModel inputModel)
        {
            const int pageSize = 10;

            IQueryable<StationReport> reportsQuery = _dbContext.StationReports
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(inputModel.SearchTerm))
            {
                string searchTerm = inputModel.SearchTerm.Trim();

                reportsQuery = reportsQuery.Where(r =>
                    r.ChargingStation.Name.Contains(searchTerm) ||
                    r.ChargingStation.Address.Contains(searchTerm) ||
                    r.ChargingStation.Operator.Name.Contains(searchTerm));
            }

            if (inputModel.ReportType.HasValue)
            {
                reportsQuery = reportsQuery.Where(r => r.ReportType == inputModel.ReportType.Value);
            }

            if (inputModel.Status.HasValue)
            {
                reportsQuery = reportsQuery.Where(r => r.Status == inputModel.Status.Value);
            }

            int totalReports = await reportsQuery.CountAsync();
            int totalPages = (int)Math.Ceiling( (double)totalReports / pageSize);
            int pageNumber = Math.Max(1, inputModel.PageNumber);

            if (totalPages > 0)
            {
                pageNumber = Math.Min(pageNumber, totalPages);
            }

            List<StationReportsIndexItemViewModel> reports = await reportsQuery
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new StationReportsIndexItemViewModel
                {
                    Id = r.Id,
                    StationName = r.ChargingStation.Name,
                    OperatorName = r.ChargingStation.Operator.Name,
                    StationAddress = r.ChargingStation.Address,
                    ReportType = r.ReportType,
                    Status = r.Status,
                    Description = r.Description,
                    CreatedAt = r.CreatedAt,
                    ExpiresAt = r.ExpiresAt,
                    ReportedBy = r.User.UserName ?? "Unknown"
                })
                .ToListAsync();

            return new StationReportsIndexViewModel
            {
                InputModel = inputModel,
                Reports = reports,
                TotalReports = totalReports,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        private static bool IsValidImageSignature(byte[] header, int length, string extension)
        {
            bool isJpeg = length >= 3 &&
                          header[0] == 0xFF &&
                          header[1] == 0xD8 &&
                          header[2] == 0xFF;

            bool isPng = length >= 8 &&
                         header[0] == 0x89 &&
                         header[1] == 0x50 &&
                         header[2] == 0x4E &&
                         header[3] == 0x47 &&
                         header[4] == 0x0D &&
                         header[5] == 0x0A &&
                         header[6] == 0x1A &&
                         header[7] == 0x0A;

            bool isWebP = length >= 12 &&
                          header[0] == 0x52 &&
                          header[1] == 0x49 &&
                          header[2] == 0x46 &&
                          header[3] == 0x46 &&
                          header[8] == 0x57 &&
                          header[9] == 0x45 &&
                          header[10] == 0x42 &&
                          header[11] == 0x50;

            return extension switch
            {
                ".jpg" or ".jpeg" => isJpeg,
                ".png" => isPng,
                ".webp" => isWebP,
                _ => false
            };
        }
    }
}