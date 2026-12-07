
using CarService.Application.Interfaces;
using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CarService.Infrastructure.Services
{
    public class OpenAiProvider : IAiProvider
    {
        private const string ModelName = "gemini-3.8-flash";

        private const string DefaultSystemPrompt =
            """
            You are an experienced automotive diagnostic assistant.

            Analyze car symptoms carefully.
            Identify possible causes and safety risks.

            Your response MUST follow this exact format:

            Diagnosis:
            Explain the possible causes.

            Recommendations:
            Provide numbered inspection and repair steps.

            Do not claim certainty when information is insufficient.
            Warn the user if driving may be dangerous.
            """;

        private readonly Client _client;

        public OpenAiProvider(IConfiguration configuration)
        {
            string apiKey = configuration["Gemini:ApiKey"]
                ?? throw new InvalidOperationException(
                    "Gemini API key is missing.");

            _client = new Client(apiKey: apiKey);
        }

        public async Task<string> GenerateDiagnosisAsync(
            string question,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                throw new ArgumentException(
                    "Question cannot be empty.",
                    nameof(question));
            }

            var config = new GenerateContentConfig
            {
                SystemInstruction = new Content
                {
                    Parts = new List<Part>
                    {
                        new Part
                        {
                            Text = DefaultSystemPrompt
                        }
                    }
                }
            };

            GenerateContentResponse response =
                await GenerateWithRetryAsync(
                    question,
                    config,
                    cancellationToken);

            string? result = response.Candidates?
                .FirstOrDefault()?
                .Content?
                .Parts?
                .FirstOrDefault()?
                .Text;

            if (string.IsNullOrWhiteSpace(result))
            {
                throw new InvalidOperationException(
                    "Gemini returned an empty response.");
            }

            return result.Trim();
        }

        private async Task<GenerateContentResponse> GenerateWithRetryAsync(
            string question,
            GenerateContentConfig config,
            CancellationToken cancellationToken)
        {
            const int maxAttempts = 3;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    var content = new Content
                    {
                        Role = "user",
                        Parts = new List<Part>
                        {
                            new Part
                            {
                                Text = question
                            }
                        }
                    };

                    return await _client.Models.GenerateContentAsync(
                        model: ModelName,
                        contents: content,
                        config: config,
                        cancellationToken: cancellationToken);
                }
                catch (Google.GenAI.ServerError)
                    when (attempt < maxAttempts)
                {
                    int delayMilliseconds = attempt * 3000;

                    await Task.Delay(
                        delayMilliseconds,
                        cancellationToken);
                }
            }

            throw new InvalidOperationException(
                "Gemini failed after multiple attempts.");
        }
    }
}
