using System.ComponentModel.DataAnnotations;

namespace LibraryApplication.DTOs.UserDtos;

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;
}