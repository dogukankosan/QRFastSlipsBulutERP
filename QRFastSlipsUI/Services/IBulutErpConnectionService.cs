using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Services;

public interface IBulutErpConnectionService
{
    Task<BulutErpTestResult> TestConnectionAsync(BulutErpSettingsInput input);
}