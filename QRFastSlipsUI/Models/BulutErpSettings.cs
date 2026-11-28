namespace QRFastSlipsUI.Models;

public class BulutErpSettings
{
    public int Id { get; set; }
    public string ClientIdEnc { get; set; } = default!;
    public string ClientSecretEnc { get; set; } = default!;
    public string UsernameEnc { get; set; } = default!;
    public string PasswordEnc { get; set; } = default!;
    public string FirmNrEnc { get; set; } = default!;
    public string BaseUrlEnc { get; set; } = default!;
    public string ServerCodeEnc { get; set; } = default!;
    public string? AccessTokenEnc { get; set; }
    public DateTime? TokenObtainedAtUtc { get; set; }
    public DateTime? TokenExpiresAtUtc { get; set; }
    public bool? LastTestResult { get; set; }
    public DateTime? LastTestedAtUtc { get; set; }
    public string? LastErrorMessage { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}