using Microsoft.EntityFrameworkCore;
using Surescript.AuthServer.Data.AuthDb;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models.Auth;

namespace Surescript.AuthServer.Services;

public class UserRepositoryService : IUserRepository
{
    private readonly AuthDbContext _db;

    public UserRepositoryService(AuthDbContext db) => _db = db;

    public Task<UserEntity?> GetByIdAsync(string id) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<UserEntity?> GetByFirebaseUidAsync(string firebaseUid) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.FirebaseUid == firebaseUid);

    public async Task CreateAsync(UserEntity user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateLastSeenAsync(string id, DateTime utcNow)
    {
        var u = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (u is null) return;
        u.LastSeenUtc = utcNow;
        u.UpdatedAtUtc = utcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(string userId)
    {
        return await _db.UserRoles.AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => x.Role)
            .ToListAsync();
    }

    public async Task AddRolesAsync(string userId, IEnumerable<string> roles)
    {
        var existing = await _db.UserRoles
            .Where(x => x.UserId == userId)
            .Select(x => x.Role)
            .ToListAsync();

        var toAdd = roles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Except(existing, StringComparer.OrdinalIgnoreCase)
            .Select(r => new UserRoleEntity { UserId = userId, Role = r });

        if (toAdd.Any())
        {
            _db.UserRoles.AddRange(toAdd);
            await _db.SaveChangesAsync();
        }
    }
}
