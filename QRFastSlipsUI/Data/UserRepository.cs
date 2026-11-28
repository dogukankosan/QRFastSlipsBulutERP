using Dapper;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Data;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;
    public UserRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }
    public async Task<int> CountActiveAdminsAsync()
    {
        using var conn = _factory.CreateConnection();
        // NOLOCK KULLANILMIYOR: bu sayaç, "en az 1 aktif admin kalmalı" güvenlik
        // kuralının temeli. Kirli/tutarsız okuma bu kuralı atlatabilir.
        // Eşzamanlılık performansı zaten RCSI (READ_COMMITTED_SNAPSHOT) ile sağlanıyor.
        const string sql = "SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1";
        return await conn.QuerySingleAsync<int>(sql);
    }
    public async Task RegisterFailedLoginAsync(int id, int maxAttempts, TimeSpan lockoutDuration)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
            UPDATE dbo.Users
            SET FailedLoginAttempts = FailedLoginAttempts + 1,
                LockoutEndUtc = CASE
                    WHEN FailedLoginAttempts + 1 >= @maxAttempts
                    THEN DATEADD(MINUTE, @lockoutMinutes, SYSUTCDATETIME())
                    ELSE LockoutEndUtc
                END
            WHERE Id = @id";
        await conn.ExecuteAsync(sql, new { id, maxAttempts, lockoutMinutes = lockoutDuration.TotalMinutes });
    }
    public async Task ResetFailedLoginAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE dbo.Users SET FailedLoginAttempts = 0, LockoutEndUtc = NULL WHERE Id = @id";
        await conn.ExecuteAsync(sql, new { id });
    }
    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT * FROM dbo.Users WHERE Username = @username";
        return await conn.QuerySingleOrDefaultAsync<User>(sql, new { username });
    }
    public async Task<User?> GetByIdAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT * FROM dbo.Users WHERE Id = @id";
        return await conn.QuerySingleOrDefaultAsync<User>(sql, new { id });
    }
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT * FROM dbo.Users ORDER BY Username";
        return await conn.QueryAsync<User>(sql);
    }
    public async Task<int> CreateAsync(User user)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
            INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role, IsActive, CreatedAtUtc)
            VALUES (@Username, @PasswordHash, @FullName, @Role, @IsActive, SYSUTCDATETIME());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        return await conn.QuerySingleAsync<int>(sql, user);
    }
    public async Task UpdateAsync(User user)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
            UPDATE dbo.Users
            SET Username = @Username,
                FullName = @FullName,
                Role = @Role,
                IsActive = @IsActive
            WHERE Id = @Id";
        await conn.ExecuteAsync(sql, user);
    }
    public async Task DeleteAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "DELETE FROM dbo.Users WHERE Id = @id";
        await conn.ExecuteAsync(sql, new { id });
    }
    public async Task SetActiveAsync(int id, bool isActive)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE dbo.Users SET IsActive = @isActive WHERE Id = @id";
        await conn.ExecuteAsync(sql, new { id, isActive });
    }
    public async Task UpdateLastLoginAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE dbo.Users SET LastLoginAtUtc = SYSUTCDATETIME() WHERE Id = @id";
        await conn.ExecuteAsync(sql, new { id });
    }
    // Şifre güncellemesi ayrı metod - controller'da hash'lenip çağrılır
    public async Task UpdatePasswordAsync(int id, string passwordHash)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE dbo.Users SET PasswordHash = @passwordHash WHERE Id = @id";
        await conn.ExecuteAsync(sql, new { id, passwordHash });
    }
}