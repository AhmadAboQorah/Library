using LibraryDomain.Entities;
namespace LibraryApplication.Interfaces.IRepository;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByHashAsync(string hash);
    Task<List<RefreshToken>> GetActiveByUserAsync(int userId, DateTime now);
    Task AddAsync(RefreshToken token);
}