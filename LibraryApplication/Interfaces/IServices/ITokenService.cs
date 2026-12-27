using LibraryDomain.Entities;

namespace LibraryApplication.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
    (string Token, string Hash) CreateRefreshToken();   
    string HashToken(string token);
    TimeSpan RefreshTokenLifetime { get; }
}