using LibraryDomain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryApplication.DTOs.BookDtos
{
    public class CreateBookDto
    {
        public string Title { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public int PublishYear { get; set; }

        public int TotalCopies { get; set; }

        public int CategoryId { get; set; }

        public List<int> AuthorIds { get; set; } = new();
        public BookPriority Priority { get; set; } = BookPriority.Medium;
    }

}
