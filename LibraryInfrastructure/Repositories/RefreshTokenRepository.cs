using LibraryApplication.Interfaces.IRepository;
using LibraryDomain.Entities;
using LibraryInfrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryInfrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly LibraryDbcontext _db;
    public RefreshTokenRepository(LibraryDbcontext db) => _db = db;

    public Task<RefreshToken?> GetByHashAsync(string hash) =>
        _db.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == hash);

    public Task<List<RefreshToken>> GetActiveByUserAsync(int userId, DateTime now) =>
        _db.RefreshTokens.Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > now).ToListAsync();

    public async Task AddAsync(RefreshToken token) => await _db.RefreshTokens.AddAsync(token);
}