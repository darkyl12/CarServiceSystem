using CarService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(User user);

        Task<RefreshToken?> GetValidAsync(string token);

        Task<RefreshToken?> GetByTokenAsync(string token);

        Task RevokeAsync(
            RefreshToken refreshToken,
            string? replacedByToken = null);

        Task RevokeAllActiveAsync(Guid userId);

    }
}

