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
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthService> _logger;
    private readonly IMapper _mapper;
    private readonly TimeProvider _time;

    public AuthService(IUserRepository users, IRefreshTokenRepository refreshTokens, IUnitOfWork uow,
                       IPasswordHasher hasher, ITokenService tokens,
                       ILogger<AuthService> logger, IMapper mapper, TimeProvider time)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _uow = uow;
        _hasher = hasher;
        _tokens = tokens;
        _logger = logger;
        _mapper = mapper;
        _time = time;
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
        var (refresh, _) = await AddRefreshTokenAsync(user.Id);
        await _uow.SaveChangesAsync();

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expires,
            RefreshToken = refresh,
            User = _mapper.Map<UserDto>(user)
        };
    }

    public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new AuthenticationFailedException("Invalid refresh token.");

        var now = _time.GetUtcNow().UtcDateTime;
        var stored = await _refreshTokens.GetByHashAsync(_tokens.HashToken(refreshToken));

        if (stored is null)
            throw new AuthenticationFailedException("Invalid refresh token.");

        // Token ملغى سابقاً وانستخدم مرة ثانية = احتمال سرقة. نلغي كل جلسات المستخدم.
        if (stored.RevokedAt is not null)
        {
            _logger.LogWarning("Refresh token reuse detected. UserId={UserId}. Revoking all sessions.", stored.UserId);
            await RevokeAllAsync(stored.UserId, now);
            await _uow.SaveChangesAsync();   // نحفظ قبل ما نرمي الخطأ، وإلا الإلغاء يضيع
            throw new AuthenticationFailedException("Invalid refresh token.");
        }

        if (stored.ExpiresAt <= now)
            throw new AuthenticationFailedException("Refresh token expired.");

        // تدوير: الجديد يحل محل القديم
        var (newPlain, newEntity) = await AddRefreshTokenAsync(stored.UserId);
        stored.RevokedAt = now;
        stored.ReplacedByTokenHash = newEntity.TokenHash;

        var (access, expires) = _tokens.CreateToken(stored.User);
        await _uow.SaveChangesAsync();

        return new AuthResponseDto
        {
            Token = access,
            ExpiresAt = expires,
            RefreshToken = newPlain,
            User = _mapper.Map<UserDto>(stored.User)
        };
    }

    public async Task LogoutAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;

        var stored = await _refreshTokens.GetByHashAsync(_tokens.HashToken(refreshToken));
        if (stored is null || stored.RevokedAt is not null) return;

        stored.RevokedAt = _time.GetUtcNow().UtcDateTime;
        await _uow.SaveChangesAsync();
        _logger.LogInformation("User logged out. UserId={UserId}", stored.UserId);
    }

    private async Task<(string Plain, RefreshToken Entity)> AddRefreshTokenAsync(int userId)
    {
        var (plain, hash) = _tokens.CreateRefreshToken();
        var now = _time.GetUtcNow().UtcDateTime;
        var entity = new RefreshToken
        {
            UserId = userId,
            TokenHash = hash,
            CreatedAt = now,
            ExpiresAt = now + _tokens.RefreshTokenLifetime
        };
        await _refreshTokens.AddAsync(entity);
        return (plain, entity);
    }

    private async Task RevokeAllAsync(int userId, DateTime now)
    {
        foreach (var t in await _refreshTokens.GetActiveByUserAsync(userId, now))
            t.RevokedAt = now;
    }
}