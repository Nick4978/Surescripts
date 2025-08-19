using Surescript.AuthServer.Models.Auth;

namespace Surescript.AuthServer.Interfaces
{
    public interface IUserRepository
    {
        Task<UserEntity?> GetByIdAsync(string id);
        Task<UserEntity?> GetByFirebaseUidAsync(string firebaseUid);

        Task CreateAsync(UserEntity user);
        Task UpdateLastSeenAsync(string id, DateTime utcNow);

        Task<IReadOnlyList<string>> GetRolesAsync(string userId);
        Task AddRolesAsync(string userId, IEnumerable<string> roles);
    }

}
