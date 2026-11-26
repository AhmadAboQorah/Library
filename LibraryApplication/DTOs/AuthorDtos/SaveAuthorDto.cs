using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryApplication.DTOs.AuthorDtos
{
    public class SaveAuthorDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Bio { get; set; }
        public string? Nationality { get; set; }

        public DateTime? BirthDate { get; set; }
    }
}
