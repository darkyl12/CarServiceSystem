using CarService.Application.DTOs.Ai;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IAiDiagnosticService
    {
        Task<AiDiagnosisDto?> CreateDiagnosisAsync(string userId,CreateAiDiagnosisDto model, CancellationToken cancellationToken = default);
        Task<IEnumerable<AiDiagnosisDto>> GetMyDiagnosesAsync(string userId, CancellationToken cancellationToken = default);
        Task<AiDiagnosisDto?> GetDiagnosisByIdAsync(string userId,Guid diagnosisId, CancellationToken cancellationToken = default);
    }
}
