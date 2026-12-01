using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryApplication.DTOs.AuthDtos
{
    public class RegisterDto
    {
       
        public string FullName { get; set; } = string.Empty;

      
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
