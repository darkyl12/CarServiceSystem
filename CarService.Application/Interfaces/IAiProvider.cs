using CarService.Application.DTOs.Ai;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IAiProvider
    {
        Task<string> GenerateDiagnosisAsync(
           string question,
           CancellationToken cancellationToken = default);
    }
}
