using Microsoft.AspNetCore.Identity;

namespace QRFastSlipsUI.Services;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<object> _hasher = new();
    public string Hash(string plainPassword)
    {
        return _hasher.HashPassword(new object(), plainPassword);
    }
    public bool Verify(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(new object(), hashedPassword, providedPassword);
        return result == PasswordVerificationResult.Success ||
               result == PasswordVerificationResult.SuccessRehashNeeded;
    }
}