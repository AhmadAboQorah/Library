using System.ComponentModel.DataAnnotations;

namespace LibraryApplication.DTOs.UserDtos;

public class UpdateProfileDto
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}