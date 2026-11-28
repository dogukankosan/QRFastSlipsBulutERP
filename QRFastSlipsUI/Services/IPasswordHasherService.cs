namespace QRFastSlipsUI.Services;

public interface IPasswordHasherService
{
    string Hash(string plainPassword);
    bool Verify(string hashedPassword, string providedPassword);
}