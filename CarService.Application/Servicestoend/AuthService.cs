using CarService.Application.DTOs.Auth;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly IRefreshTokenService _refreshTokenService;

        public AuthService(UserManager<User> userManager, IConfiguration configuration, ITokenService tokenService, IEmailService emailService, IRefreshTokenService refreshTokenService    )
        {
            _emailService = emailService;
            _tokenService = tokenService;
            _configuration = configuration;
            _userManager = userManager;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<AuthResponseDto> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User not Found"
                };
            }
            if (user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Email is already confirmed."
                };
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = string.Join(", ",
                        result.Errors.Select(e => e.Description))
                };
            }

            return new AuthResponseDto
            {
                Success = true,
                Message = "Email confirmed successfully."
            };
        }

        public async Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto model)
        {
            var user = await   _userManager.FindByEmailAsync(model.Email);

            if (user == null || !user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "user not found or email not confirmed"

                };
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resturl = _configuration["App:PasswordResetUrl"];
            var link = $"{resturl}?email={Uri.EscapeDataString(user.Email!)}" +
               $"&token={Uri.EscapeDataString(token)}";

            var body = $"""
                <h2>Password Reset</h2>
                <p>Click the link below to reset your password:</p>
                <a href="{link}">Reset Password</a>
                """;

            await _emailService.SendEmailAsync(
                user.Email!,
                "Password Reset",
                body);

            return new AuthResponseDto
            {
                Success = true,
                Message = "If the account exists, a password reset email will be sent."
            };
        }

        public async Task<AuthResponseDto> LoginAsyn(LoginDto Model)
        {

            var user = await _userManager.FindByEmailAsync(Model.Email);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User Not found"

                };
            }
            if (!user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Please confirm your email first."
                };

            }
            var PasswordVaild = await _userManager.CheckPasswordAsync(user, Model.Password);
            if (!PasswordVaild)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invaild email or password"
                };
            }
            var token = await _tokenService.GenerateAccessTokenAsync(user);
            var refreshToken = await _refreshTokenService.CreateAsync(user);
            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful.",
                Token = token,
                RefreshToken=refreshToken
            };
        }

        public async Task<AuthResponseDto> LogoutAsync(RefreshTokenRequestDto model)
        {
            var refreshToken = await _refreshTokenService.GetValidAsync(model.RefreshToken);
            if(refreshToken == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "invalid or expired refreash token"
                };

            }
            await _refreshTokenService.RevokeAsync(refreshToken);
            return new AuthResponseDto
            {
                Success = true,
                Message = "Logged out successfully."
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(
    RefreshTokenRequestDto model)
        {
            var oldRefreshToken =
                await _refreshTokenService.GetByTokenAsync(model.RefreshToken);

            if (oldRefreshToken == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid refresh token."
                };
            }

            // Detect reuse of a previously rotated token
            if (oldRefreshToken.RevokedAt != null &&
                oldRefreshToken.ReplacedByTokenHash != null)
            {
                await _refreshTokenService.RevokeAllActiveAsync(
                    oldRefreshToken.UserId);

                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Refresh token reuse detected. Please log in again."
                };
            }

            if (oldRefreshToken.RevokedAt != null ||
                oldRefreshToken.ExpiresAt <= DateTime.UtcNow)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid or expired refresh token."
                };
            }

            var user = await _userManager.FindByIdAsync(
                oldRefreshToken.UserId.ToString());

            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            var newAccessToken =
                await _tokenService.GenerateAccessTokenAsync(user);

            var newRefreshToken =
                await _refreshTokenService.CreateAsync(user);

            await _refreshTokenService.RevokeAsync(
                oldRefreshToken,
                newRefreshToken);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Token refreshed successfully.",
                Token = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }


        public async Task<AuthResponseDto> RegistrationAsyn(RegisterDto model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Passwords do not match."
                };
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email already exists."
                };
            }

            var user = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = model.Address,
                State = model.State,
                City = model.City,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            // 1. Create the user first
            var createResult = await _userManager.CreateAsync(user, model.Password);

            if (!createResult.Succeeded)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = string.Join(", ",
                        createResult.Errors.Select(e => e.Description))
                };
            }

            // 2. Assign Customer role
            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                return new AuthResponseDto
                {
                    Success = false,
                    Message = string.Join(", ",
                        roleResult.Errors.Select(e => e.Description))
                };
            }

            // 3. Generate email confirmation token
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var apiBaseUrl = _configuration["App:ApiBaseUrl"];

            var confirmationLink =
                $"{apiBaseUrl}/api/auth/confirm-email" +
                $"?userId={Uri.EscapeDataString(user.Id.ToString())}" +
                $"&token={Uri.EscapeDataString(token)}";

            // 4. Send confirmation email
            var emailBody = $"""
                <h2>Welcome to Car Service!</h2>
                <p>Thank you for registering.</p>
                <p>Please confirm your email by clicking the link below:</p>
                <a href="{confirmationLink}">Confirm My Email</a>
                """;

            await _emailService.SendEmailAsync(
                user.Email!,
                "Confirm Your Email - Car Service",
                emailBody);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Registration successful. Please check your email to confirm your account."
            };
        }


        public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Passwords do not match."
                };
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid password reset request."
                };
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.NewPassword);

            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = string.Join(", ", result.Errors.Select(e => e.Description))
                };
            }

            return new AuthResponseDto
            {
                Success = true,
                Message = "Password has been reset successfully."
            };
        }

        public  async Task<AuthResponseDto> ResendConfirmationAsync(ResendConfirmationDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null || user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "If the account exists and needs confirmation, a new email will be sent."
                };
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var apiBaseUrl = _configuration["App:ApiBaseUrl"];

            var confirmationLink =
                $"{apiBaseUrl}/api/auth/confirm-email" +
                $"?userId={Uri.EscapeDataString(user.Id.ToString())}" +
                $"&token={Uri.EscapeDataString(token)}";

            var body = $"""
                <h2>Email Confirmation</h2>
                <p>Click the link below to confirm your email:</p>
                <a href="{confirmationLink}">Confirm Email</a>
                """;

            await _emailService.SendEmailAsync(
                user.Email!,
                "Confirm Your Email",
                body);

            return new AuthResponseDto
            {
                Success = true,
                Message = "If the account exists and needs confirmation, a new email will be sent."
            };
        }
    }
}
    

