using LibraryApplication.DTOs;
using LibraryApplication.DTOs.UserDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryApplication.Interfaces.IServices;
using LibraryApplication.Settings;
using LibraryDomain.Entities;
using Microsoft.Extensions.Options;

namespace LibraryApplication.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly ILoanRepository _loans;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly IFileStorage _storage;
    private readonly UploadSettings _settings;


    public UserService(IUserRepository users, ILoanRepository loans,
                   IUnitOfWork uow, IPasswordHasher hasher,
                   IFileStorage storage, IOptions<UploadSettings> options)
    {
        _users = users;
        _loans = loans;
        _uow = uow;
        _hasher = hasher;
        _storage = storage;
        _settings = options.Value;
    }

    public async Task<UserProfileDto> GetProfileAsync(int userId)
    {
        var user = await _users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        var now = DateTime.UtcNow;
        var all = (await _loans.GetAllByUserAsync(userId))
            .OrderByDescending(l => l.LoanDate)
            .Select(l => new ProfileLoanDto
            {
                Id = l.Id,
                BookId = l.BookId,
                BookTitle = l.Book?.Title ?? string.Empty,
                LoanDate = l.LoanDate,
                DueDate = l.DueDate,
                ReturnDate = l.ReturnDate,
                Status = l.ReturnDate != null ? "Returned"
                       : now > l.DueDate ? "Overdue" : "Active"
            }).ToList();

        return new UserProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            PhoneNumber = user.PhoneNumber,
            AvatarUrl = user.AvatarUrl,
            TotalLoans = all.Count,
            ActiveLoans = all.Count(x => x.Status == "Active"),
            OverdueLoans = all.Count(x => x.Status == "Overdue"),
            ReturnedLoans = all.Count(x => x.Status == "Returned"),
            RecentLoans = all.Take(5).ToList()
        };
    }

    public async Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        user.FullName = dto.FullName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();
        await _uow.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        if (!_hasher.Verify(dto.CurrentPassword, user.PasswordHash))
            throw new BusinessRuleException("Current password is incorrect.");

        if (dto.CurrentPassword == dto.NewPassword)
            throw new BusinessRuleException("The new password must be different from the current one.");

        user.PasswordHash = _hasher.Hash(dto.NewPassword);
        await _uow.SaveChangesAsync();
    }
    public async Task<string> UploadAvatarAsync(int userId, Stream content, string fileName, long length)
    {
        var user = await _users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        if (length <= 0 || length > _settings.MaxAvatarBytes)
            throw new BusinessRuleException($"Image must be between 1 byte and {_settings.MaxAvatarBytes / 1024 / 1024} MB.");

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (!_settings.AllowedExtensions.Contains(ext))
            throw new BusinessRuleException($"Allowed image types: {string.Join(", ", _settings.AllowedExtensions)}.");

        var header = new byte[12];
        var read = await content.ReadAsync(header.AsMemory(0, header.Length));
        content.Position = 0;
        if (!IsImage(header, read))
            throw new BusinessRuleException("The file is not a valid image.");

        var oldUrl = user.AvatarUrl;
        user.AvatarUrl = await _storage.SaveAsync(content, ext);
        await _uow.SaveChangesAsync();

        if (!string.IsNullOrEmpty(oldUrl)) _storage.Delete(oldUrl);

        return user.AvatarUrl;
    }

    private static bool IsImage(byte[] h, int n) =>
        n >= 4 && (
            (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) ||
            (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) ||
            (n >= 12 && h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
                     && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50));
}