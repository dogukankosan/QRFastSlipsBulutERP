namespace QRFastSlipsUI.Models;

public class BulutErpSettingsViewModel
{
    public BulutErpSettingsInput Input { get; set; } = new();
    public bool HasExistingSettings { get; set; }
    public bool? LastTestResult { get; set; }
    public DateTime? LastTestedAtUtc { get; set; }
    public string? LastErrorMessage { get; set; }
}