using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Models;
using QRFastSlipsUI.Services;
using System.Security.Claims;

namespace QRFastSlipsUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasherService _passwordHasher;
        public UsersController(IUserRepository userRepository, IPasswordHasherService passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }
        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            ViewBag.CurrentUserId = CurrentUserId;
            return View(users);
        }
        public IActionResult Create()
        {
            return View(new UserCreateInput());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateInput input)
        {
            if (!ModelState.IsValid)
                return View(input);
            User? existing = await _userRepository.GetByUsernameAsync(input.Username);
            if (existing is not null)
            {
                ModelState.AddModelError(nameof(input.Username), "Bu kullanıcı adı zaten kayıtlı.");
                return View(input);
            }
            User? user = new User
            {
                Username = input.Username,
                PasswordHash = _passwordHasher.Hash(input.Password),
                FullName = input.FullName,
                Role = input.Role,
                IsActive = true
            };
            await _userRepository.CreateAsync(user);
            TempData["SuccessMessage"] = "Kullanıcı başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int id)
        {
            User? user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                return NotFound();
            UserEditInput input = new UserEditInput
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive
            };
            ViewBag.IsSelf = user.Id == CurrentUserId;
            return View(input);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditInput input)
        {
            User? user = await _userRepository.GetByIdAsync(input.Id);
            if (user is null)
                return NotFound();
            bool isSelf = user.Id == CurrentUserId;
            ViewBag.IsSelf = isSelf;
            if (!ModelState.IsValid)
                return View(input);
            // --- Kural: Kendini pasife alamaz ---
            if (isSelf && !input.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Kendi hesabınızı pasife alamazsınız.");
                return View(input);
            }
            // --- Kural: Kendi rolünü değiştiremez ---
            if (isSelf && input.Role != user.Role)
            {
                ModelState.AddModelError(string.Empty, "Kendi rolünüzü değiştiremezsiniz.");
                return View(input);
            }
            // --- Kural: Sistemde en az 1 aktif admin kalmalı ---
            bool wasActiveAdmin = user.Role == "Admin" && user.IsActive;
            bool willBeActiveAdmin = input.Role == "Admin" && input.IsActive;
            if (wasActiveAdmin && !willBeActiveAdmin)
            {
                var activeAdminCount = await _userRepository.CountActiveAdminsAsync();
                if (activeAdminCount <= 1)
                {
                    ModelState.AddModelError(string.Empty,
                        "Sistemde en az bir aktif Admin bulunmalıdır. Bu son aktif admin olduğu için rolü/durumu değiştirilemez.");
                    return View(input);
                }
            }
            user.Username = input.Username;
            user.FullName = input.FullName;
            user.Role = input.Role;
            user.IsActive = input.IsActive;
            await _userRepository.UpdateAsync(user);
            if (!string.IsNullOrWhiteSpace(input.NewPassword))
            {
                string? newHash = _passwordHasher.Hash(input.NewPassword);
                await _userRepository.UpdatePasswordAsync(user.Id, newHash);
            }
            // --- Kendi bilgilerini düzenlediyse, cookie'yi güncel bilgiyle yeniden imzala ---
            // (Böylece çıkış/giriş yapmasına gerek kalmadan navbar'daki isim anında güncellenir)
            if (isSelf)
            {
                List<Claim> claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.Role, user.Role)
    };
                ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                ClaimsPrincipal principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });
            }
            TempData["SuccessMessage"] = "Kullanıcı güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            if (id == CurrentUserId)
            {
                TempData["ErrorMessage"] = "Kendi hesabınızı pasife alamazsınız.";
                return RedirectToAction(nameof(Index));
            }
            User user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                return NotFound();
            // Aktif admin'i pasife almaya çalışıyorsa ve son admin ise engelle
            if (user.Role == "Admin" && user.IsActive)
            {
                int activeAdminCount = await _userRepository.CountActiveAdminsAsync();
                if (activeAdminCount <= 1)
                {
                    TempData["ErrorMessage"] = "Sistemde en az bir aktif Admin bulunmalıdır. Bu son aktif admin pasife alınamaz.";
                    return RedirectToAction(nameof(Index));
                }
            }
            await _userRepository.SetActiveAsync(id, !user.IsActive);
            TempData["SuccessMessage"] = user.IsActive ? "Kullanıcı pasife alındı." : "Kullanıcı aktif edildi.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == CurrentUserId)
            {
                TempData["ErrorMessage"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction(nameof(Index));
            }
        User? user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                return NotFound();
            if (user.Role == "Admin" && user.IsActive)
            {
                int activeAdminCount = await _userRepository.CountActiveAdminsAsync();
                if (activeAdminCount <= 1)
                {
                    TempData["ErrorMessage"] = "Sistemde en az bir aktif Admin bulunmalıdır. Bu son aktif admin silinemez.";
                    return RedirectToAction(nameof(Index));
                }
            }
            try
            {
                await _userRepository.DeleteAsync(id);
                TempData["SuccessMessage"] = "Kullanıcı silindi.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                // Foreign key ihlali - bu kullanıcının gönderilmiş fişleri var, silinemez
                TempData["ErrorMessage"] = "Bu kullanıcının gönderdiği fişler olduğu için silinemiyor. Bunun yerine kullanıcıyı pasife alabilirsiniz.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}