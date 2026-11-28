using Dapper;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Data;

public class BulutErpSettingsRepository : IBulutErpSettingsRepository
{
    private readonly IDbConnectionFactory _factory;
    public BulutErpSettingsRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }
    public async Task<BulutErpSettings?> GetAsync()
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT * FROM dbo.BulutErpSettings WITH (NOLOCK) WHERE Id = 1";
        return await conn.QuerySingleOrDefaultAsync<BulutErpSettings>(sql);
    }
    public async Task SaveAsync(BulutErpSettings settings)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
        MERGE dbo.BulutErpSettings AS target
        USING (SELECT 1 AS Id) AS source
        ON target.Id = source.Id
        WHEN MATCHED THEN
            UPDATE SET
                ClientIdEnc = @ClientIdEnc,
                ClientSecretEnc = @ClientSecretEnc,
                UsernameEnc = @UsernameEnc,
                PasswordEnc = @PasswordEnc,
                FirmNrEnc = @FirmNrEnc,
                BaseUrlEnc = @BaseUrlEnc,
                ServerCodeEnc = @ServerCodeEnc,
                UpdatedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN
            INSERT (Id, ClientIdEnc, ClientSecretEnc, UsernameEnc, PasswordEnc, FirmNrEnc, BaseUrlEnc, ServerCodeEnc, CreatedAtUtc, UpdatedAtUtc)
            VALUES (1, @ClientIdEnc, @ClientSecretEnc, @UsernameEnc, @PasswordEnc, @FirmNrEnc, @BaseUrlEnc, @ServerCodeEnc, SYSUTCDATETIME(), SYSUTCDATETIME());";
        await conn.ExecuteAsync(sql, settings);
    }
    public async Task UpdateTestResultAsync(bool isSuccess, string? accessTokenEnc, DateTime? expiresAtUtc, string? errorMessage)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
            UPDATE dbo.BulutErpSettings
            SET LastTestResult = @isSuccess,
                LastTestedAtUtc = SYSUTCDATETIME(),
                LastErrorMessage = @errorMessage,
                AccessTokenEnc = CASE WHEN @isSuccess = 1 THEN @accessTokenEnc ELSE AccessTokenEnc END,
                TokenObtainedAtUtc = CASE WHEN @isSuccess = 1 THEN SYSUTCDATETIME() ELSE TokenObtainedAtUtc END,
                TokenExpiresAtUtc = CASE WHEN @isSuccess = 1 THEN @expiresAtUtc ELSE TokenExpiresAtUtc END,
                UpdatedAtUtc = SYSUTCDATETIME()
            WHERE Id = 1;";
        await conn.ExecuteAsync(sql, new { isSuccess, accessTokenEnc, expiresAtUtc, errorMessage });
    }
}