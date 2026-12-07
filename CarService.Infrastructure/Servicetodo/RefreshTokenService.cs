using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace CarService.Infrastructure.Servicetodo
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public RefreshTokenService(ApplicationDbContext applicationDbContext,IConfiguration configuration)
        {
            _context=applicationDbContext;
            _configuration=configuration;
        }
        public  async Task<string> CreateAsync(User user)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            var refreshToken = Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');

            // Hash the token before storing it
            var tokenHash = HashToken(refreshToken);

            var durationInDays = int.Parse(
                _configuration["RefreshToken:DurationInDays"]!);

            var tokenEntity = new RefreshToken
            {
                TokenHash = tokenHash,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(durationInDays)
            };

            await _context.RefreshTokens.AddAsync(tokenEntity);
            await _context.SaveChangesAsync();

            // Return the original token, not the hash
            return refreshToken;
        }

        public async Task<RefreshToken?> GetValidAsync(string token)
        {
            var tokenHash = HashToken(token);

            return await _context.RefreshTokens
                .FirstOrDefaultAsync(r =>
                    r.TokenHash == tokenHash &&
                    r.RevokedAt == null &&
                    r.ExpiresAt > DateTime.UtcNow);
        }

        public async Task RevokeAsync(
            RefreshToken refreshToken,
            string? replacedByToken = null)
        {
            refreshToken.RevokedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(replacedByToken))
            {
                refreshToken.ReplacedByTokenHash =
                    HashToken(replacedByToken);
            }

            await _context.SaveChangesAsync();
        }

        private static string HashToken(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

            return Convert.ToHexString(bytes);
        }

        public  async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            var tokenhash = HashToken(token);
            return await _context.RefreshTokens.FirstOrDefaultAsync(r=>r.TokenHash == tokenhash);
        }

        public async Task RevokeAllActiveAsync(Guid userId)
        {
            var activeTokens = await _context.RefreshTokens
            .Where(r =>
           r.UserId == userId &&
           r.RevokedAt == null &&
           r.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();

            foreach (var token in activeTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }
    }
}

