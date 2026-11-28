using Microsoft.AspNetCore.DataProtection;

namespace QRFastSlipsUI.Services;

public class EncryptionService : IEncryptionService
{
    private readonly IDataProtector _protector;
    public EncryptionService(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("BulutErpSettings.v1");
    }
    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;
        return _protector.Protect(plainText);
    }
    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
            return string.Empty;
        return _protector.Unprotect(cipherText);
    }
}