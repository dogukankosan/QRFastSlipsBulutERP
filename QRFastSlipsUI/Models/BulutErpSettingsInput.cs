using System.ComponentModel.DataAnnotations;

namespace QRFastSlipsUI.Models;

public class BulutErpSettingsInput
{
    [Required(ErrorMessage = "Client Id zorunludur.")]
    [RegularExpression(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$",
        ErrorMessage = "Client Id, GUID formatında olmalıdır (örn: 9635dc29-f019-485Q-9813-94f046bedd11).")]
    public string ClientId { get; set; } = default!;

    [Required(ErrorMessage = "Client Secret zorunludur.")]
    [RegularExpression(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$",
        ErrorMessage = "Client Secret, GUID formatında olmalıdır (örn: v95ee555-a5d4-43c7-91f0-bdd9a9db149h).")]
    public string ClientSecret { get; set; } = default!;

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [EmailAddress(ErrorMessage = "Kullanıcı adı geçerli bir e-posta adresi olmalıdır.")]
    public string Username { get; set; } = default!;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(4, ErrorMessage = "Şifre en az 4 karakter olmalıdır.")]
    public string Password { get; set; } = default!;

    [Required(ErrorMessage = "Firma no zorunludur.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "Firma no sadece rakamlardan oluşmalıdır (örn: 59).")]
    public string FirmNr { get; set; } = default!;

    [Required(ErrorMessage = "Sunucu adresi (BaseURL) zorunludur.")]
    [Url(ErrorMessage = "Sunucu adresi geçerli bir URL olmalıdır (örn: https://apigateway.logo.cloud).")]
    public string BaseUrl { get; set; } = default!;

    [Required(ErrorMessage = "Server kodu zorunludur.")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Server kodu sadece harf, rakam ve tire içerebilir (örn: ERP-10).")]
    public string ServerCode { get; set; } = default!;
}