using LibraryApplication.DTOs.AuthDtos;
using LibraryApplication.DTOs.UserDtos;
using LibraryApplication.Exceptions;
using LibraryApplication.Interfaces;
using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using LibraryDomain.Enums;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace LibraryApplication.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthService> _logger;
    private readonly IMapper _mapper;

    public AuthService(IUserRepository users, IUnitOfWork uow,
                       IPasswordHasher hasher, ITokenService tokens,
                       ILogger<AuthService> logger, IMapper mapper)
    {
        _users = users;
        _uow = uow;
        _hasher = hasher;
        _tokens = tokens;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _users.EmailExistsAsync(email))
            throw new BusinessRuleException("This email is already registered.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(dto.Password),
            Role = UserRole.User
        };

        await _users.AddAsync(user);
        await _uow.SaveChangesAsync();

        _logger.LogInformation("User registered. UserId={UserId}", user.Id);

        return _mapper.Map<UserDto>(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());

        if (user == null || !_hasher.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Login failed. Email={Email}", dto.Email);
            throw new AuthenticationFailedException("Invalid email or password.");
        }

        _logger.LogInformation("User logged in. UserId={UserId} Role={Role}", user.Id, user.Role);

        var (token, expires) = _tokens.CreateToken(user);
        return new AuthResponseDto { Token = token, ExpiresAt = expires, User = _mapper.Map<UserDto>(user) };
    }
}