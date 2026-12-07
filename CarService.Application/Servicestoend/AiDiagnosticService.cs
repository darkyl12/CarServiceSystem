
using CarService.Application.DTOs.Ai;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Domain.Interfaces;

namespace CarService.Infrastructure.Services
{
    public class AiDiagnosticService : IAiDiagnosticService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAiProvider _aiProvider;

        public AiDiagnosticService(
            IUnitOfWork unitOfWork,
            IAiProvider aiProvider)
        {
            _unitOfWork = unitOfWork;
            _aiProvider = aiProvider;
        }

        public async Task<AiDiagnosisDto?> CreateDiagnosisAsync(
            string userId,
            CreateAiDiagnosisDto model,
            CancellationToken cancellationToken = default)
        {
            if (!Guid.TryParse(userId, out Guid userGuid))
                throw new ArgumentException("Invalid user ID.");

            // 1. Verify that the car belongs to this user
            var car = await _unitOfWork.Cars.Getbyid(model.CarId);

            if (car == null || car.UserId != userGuid || car.IsDeleted)
                return null;

            // 2. Create a pending diagnosis log
            var log = new AiDiagnosticLog
            {
                Id = Guid.NewGuid(),
                UserId = userGuid,
                CarId = model.CarId,
                Question = model.Description,
                ImageUrl = model.ImageUrl,
                Status = DiagnosisStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.AiDiagnoses.AddAsyn(log);
            await _unitOfWork.SaveChangesAsync();

            try
            {
                // 3. Mark diagnosis as processing
                log.Status = DiagnosisStatus.Processing;

                _unitOfWork.AiDiagnoses.Update(log);
                await _unitOfWork.SaveChangesAsync();

                // 4. Generate AI response
                string prompt =
                    $"Car: {car.Year} {car.Brand} {car.Model}\n" +
                    $"Problem: {model.Description}";

                string aiResponse =
                    await _aiProvider.GenerateDiagnosisAsync(
                        prompt,
                        cancellationToken);

                // 5. Parse AI response
                ParseAiResponse(
                    aiResponse,
                    out string diagnosis,
                    out string recommendations);

                // 6. Save completed diagnosis
                log.AiResponse = aiResponse;
                log.Status = DiagnosisStatus.Completed;
                log.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.AiDiagnoses.Update(log);
                await _unitOfWork.SaveChangesAsync();

                return new AiDiagnosisDto
                {
                    Id = log.Id,
                    CarId = model.CarId,
                    Description = model.Description,
                    Diagnosis = diagnosis,
                    Recommendations = recommendations,
                    CreatedAt = log.CreatedAt
                };
            }
            catch (Exception ex)
            {
                log.Status = DiagnosisStatus.Failed;
                log.ErrorMessage = ex.Message;
                log.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.AiDiagnoses.Update(log);
                await _unitOfWork.SaveChangesAsync();

                throw;
            }
        }


        private void ParseAiResponse(
            string response,
            out string diagnosis,
            out string recommendations)
        {
            if (string.IsNullOrWhiteSpace(response))
            {
                diagnosis = "No diagnosis available.";
                recommendations = "No recommendations available.";
                return;
            }

            // Remove Markdown bold formatting from headings.
            string normalized = response.Replace("**", "").Trim();

            const string diagnosisHeader = "Diagnosis:";
            const string recommendationsHeader = "Recommendations:";

            int diagnosisIndex = normalized.IndexOf(
                diagnosisHeader,
                StringComparison.OrdinalIgnoreCase);

            int recommendationsIndex = normalized.IndexOf(
                recommendationsHeader,
                StringComparison.OrdinalIgnoreCase);

            // If Gemini doesn't follow the expected format,
            // preserve the complete response instead of throwing.
            if (diagnosisIndex == -1)
            {
                diagnosis = normalized;
                recommendations = "No separate recommendations provided.";
                return;
            }

            int diagnosisStart = diagnosisIndex + diagnosisHeader.Length;

            if (recommendationsIndex == -1)
            {
                diagnosis = normalized.Substring(diagnosisStart).Trim();
                recommendations = "No separate recommendations provided.";
                return;
            }

            diagnosis = normalized.Substring(
                diagnosisStart,
                recommendationsIndex - diagnosisStart).Trim();

            int recommendationsStart =
                recommendationsIndex + recommendationsHeader.Length;

            recommendations = normalized.Substring(
                recommendationsStart).Trim();

            if (string.IsNullOrWhiteSpace(diagnosis))
                diagnosis = "No diagnosis available.";

            if (string.IsNullOrWhiteSpace(recommendations))
                recommendations = "No recommendations available.";
        }


        public async Task<IEnumerable<AiDiagnosisDto>> GetMyDiagnosesAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            if (!Guid.TryParse(userId, out Guid userGuid))
                throw new ArgumentException("Invalid user ID.");

            var logs = await _unitOfWork.AiDiagnoses.FindAsync(
                x => x.UserId == userGuid && !x.IsDeleted);

            return logs.Select(log =>
            {
                ParseAiResponse(
                    log.AiResponse ?? string.Empty,
                    out string diagnosis,
                    out string recommendations);

                return new AiDiagnosisDto
                {
                    Id = log.Id,
                    CarId = log.CarId ?? Guid.Empty,
                    Description = log.Question,
                    Diagnosis = diagnosis,
                    Recommendations = recommendations,
                    CreatedAt = log.CreatedAt
                };
            }).ToList();
        }

        public async Task<AiDiagnosisDto?> GetDiagnosisByIdAsync(
            string userId,
            Guid diagnosisId,
            CancellationToken cancellationToken = default)
        {
            if (!Guid.TryParse(userId, out Guid userGuid))
                throw new ArgumentException("Invalid user ID.");

            var log = await _unitOfWork.AiDiagnoses.Getbyid(diagnosisId);

            if (log == null ||
                log.IsDeleted ||
                log.UserId != userGuid ||
                log.Status != DiagnosisStatus.Completed)
            {
                return null;
            }

            ParseAiResponse(
                log.AiResponse ?? string.Empty,
                out string diagnosis,
                out string recommendations);

            return new AiDiagnosisDto
            {
                Id = log.Id,
                CarId = log.CarId ?? Guid.Empty,
                Description = log.Question,
                Diagnosis = diagnosis,
                Recommendations = recommendations,
                CreatedAt = log.CreatedAt
            };
        }
    }
}
