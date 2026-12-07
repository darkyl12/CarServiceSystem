using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string? Token { get; set; }
        public string Message { get; set; }
        public string? RefreshToken { get; set; }
        public bool  Success { get; set; }

    }
}
