using CarService.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IAuthService
    {
        public Task<AuthResponseDto> RegistrationAsyn(RegisterDto model);
        public Task<AuthResponseDto> LoginAsyn(LoginDto model);
        Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenRequestDto model);
        Task<AuthResponseDto> ConfirmEmailAsync(
        string userId,
        string token);
        Task<AuthResponseDto> LogoutAsync(RefreshTokenRequestDto model);

        Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto model);

        Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto model);
        Task<AuthResponseDto> ResendConfirmationAsync(ResendConfirmationDto model);
    }
}
