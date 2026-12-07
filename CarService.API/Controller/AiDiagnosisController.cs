using CarService.Application.DTOs.Ai;
using CarService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace CarService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [EnableRateLimiting("AiPolicy")]
    public class AiDiagnosisController : ControllerBase
    {
        private readonly IAiDiagnosticService _aiDiagnosticService;

        public AiDiagnosisController(
            IAiDiagnosticService aiDiagnosticService)
        {
            _aiDiagnosticService = aiDiagnosticService;
        }

        // POST: api/AiDiagnosis
        [AllowAnonymous]
        [HttpPost("send a text")]
        public async Task<IActionResult> CreateDiagnosis(
            [FromBody] CreateAiDiagnosisDto model,
            CancellationToken cancellationToken)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _aiDiagnosticService.CreateDiagnosisAsync(
                userId,
                model,
                cancellationToken);

            if (result == null)
                return NotFound("Car not found or doesn't belong to you.");

            return CreatedAtAction(
                nameof(GetDiagnosisById),
                new { id = result.Id },
                result);
        }

        // GET: api/AiDiagnosis
        [AllowAnonymous]
        [HttpGet("get all Diagnosis in chat")]

        public async Task<IActionResult> GetMyDiagnoses(
            CancellationToken cancellationToken)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var diagnoses =
                await _aiDiagnosticService.GetMyDiagnosesAsync(
                    userId,
                    cancellationToken);

            return Ok(diagnoses);
        }

        // GET: api/AiDiagnosis/{id}
        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDiagnosisById(
            Guid id,
            CancellationToken cancellationToken)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var diagnosis =
                await _aiDiagnosticService.GetDiagnosisByIdAsync(
                    userId,
                    id,
                    cancellationToken);

            if (diagnosis == null)
                return NotFound("Diagnosis not found.");

            return Ok(diagnosis);
        }
    }
}