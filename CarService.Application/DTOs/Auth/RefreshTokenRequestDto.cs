using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Auth
{
    public class RefreshTokenRequestDto
    {
        public string RefreshToken { get; set; } = null!;
    }
}
