
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Data;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(int id);
    Task<IEnumerable<User>> GetAllAsync();
    Task<int> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(int id);
    Task SetActiveAsync(int id, bool isActive);
    Task UpdateLastLoginAsync(int id);
    Task UpdatePasswordAsync(int id, string passwordHash);
    Task RegisterFailedLoginAsync(int id, int maxAttempts, TimeSpan lockoutDuration);
    Task ResetFailedLoginAsync(int id);
    Task<int> CountActiveAdminsAsync();
}