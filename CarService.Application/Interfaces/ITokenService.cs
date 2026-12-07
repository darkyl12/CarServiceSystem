using CarService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateAccessTokenAsync(User user);
    }
}
