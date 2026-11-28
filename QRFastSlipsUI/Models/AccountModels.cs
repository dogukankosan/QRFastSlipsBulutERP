using System.ComponentModel.DataAnnotations;

namespace QRFastSlipsUI.Models;

public class LoginInput
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    public string Username { get; set; } = default!;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; } = default!;
}

public class UserCreateInput
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-100 karakter olmalıdır.")]
    public string Username { get; set; } = default!;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    public string Password { get; set; } = default!;

    public string? FullName { get; set; }

    [Required(ErrorMessage = "Rol seçimi zorunludur.")]
    public string Role { get; set; } = "User";
}

public class UserEditInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-100 karakter olmalıdır.")]
    public string Username { get; set; } = default!;

    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    // Boş bırakılırsa şifre değiştirilmez
    public string? NewPassword { get; set; }

    public string? FullName { get; set; }

    [Required(ErrorMessage = "Rol seçimi zorunludur.")]
    public string Role { get; set; } = "User";

    public bool IsActive { get; set; }
}