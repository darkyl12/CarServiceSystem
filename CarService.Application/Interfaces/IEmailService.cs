using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to , string subject, string body);
    }
}
