using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Auth
{
    public class AssignRoleDto
    {
        public Guid userID {  get; set; }
        public string roleName { get; set; }
    }
}
