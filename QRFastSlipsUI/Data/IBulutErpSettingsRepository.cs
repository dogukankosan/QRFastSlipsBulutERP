using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Data;
public interface IBulutErpSettingsRepository
{
    Task<BulutErpSettings?> GetAsync();
    Task SaveAsync(BulutErpSettings settings);
    Task UpdateTestResultAsync(bool isSuccess, string? accessTokenEnc, DateTime? expiresAtUtc, string? errorMessage);
}