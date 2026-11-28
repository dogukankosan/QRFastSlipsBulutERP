using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Models;
using QRFastSlipsUI.Services;

namespace QRFastSlipsUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LogoSettingsController : Controller
    {
        private readonly IBulutErpSettingsRepository _repository;
        private readonly IEncryptionService _encryptionService;
        private readonly IBulutErpConnectionService _connectionService;
        public LogoSettingsController(
            IBulutErpSettingsRepository repository,
            IEncryptionService encryptionService,
            IBulutErpConnectionService connectionService)
        {
            _repository = repository;
            _encryptionService = encryptionService;
            _connectionService = connectionService;
        }
        public async Task<IActionResult> Index()
        {
            BulutErpSettingsViewModel? vm = await BuildViewModelAsync();
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Test(BulutErpSettingsInput input)
        {
            if (!ModelState.IsValid)
            {
                BulutErpSettingsViewModel? vm = await BuildViewModelAsync(input);
                return View("Index", vm);
            }
            // --- 1. BAĞLANTIYI TEST ET (henüz hiçbir şey kaydetmiyoruz) ---
            BulutErpTestResult? testResult = await _connectionService.TestConnectionAsync(input);
            if (!testResult.Success)
            {
                // Başarısız: hiçbir şey kaydetmiyoruz, sadece hatayı gösteriyoruz
                BulutErpSettingsViewModel? vm = await BuildViewModelAsync(input);
                vm.LastTestResult = false;
                vm.LastTestedAtUtc = DateTime.UtcNow;
                vm.LastErrorMessage = testResult.ErrorMessage;
                TempData["ErrorMessage"] = $"Bağlantı başarısız: {testResult.ErrorMessage}";
                return View("Index", vm);
            }
            // --- 2. TEST BAŞARILI: ŞİMDİ ŞİFRELEYİP KAYDET ---
            BulutErpSettings settings = new BulutErpSettings
            {
                ClientIdEnc = _encryptionService.Encrypt(input.ClientId),
                ClientSecretEnc = _encryptionService.Encrypt(input.ClientSecret),
                UsernameEnc = _encryptionService.Encrypt(input.Username),
                PasswordEnc = _encryptionService.Encrypt(input.Password),
                FirmNrEnc = _encryptionService.Encrypt(input.FirmNr),
                BaseUrlEnc = _encryptionService.Encrypt(input.BaseUrl),
                ServerCodeEnc = _encryptionService.Encrypt(input.ServerCode)
            };
            await _repository.SaveAsync(settings);
            await _repository.UpdateTestResultAsync(
                isSuccess: true,
                accessTokenEnc: _encryptionService.Encrypt(testResult.AccessToken!),
                expiresAtUtc: testResult.ExpiresAtUtc,
                errorMessage: null);
            TempData["SuccessMessage"] = "Bağlantı başarılı, ayarlar kaydedildi ve token alındı.";
            return RedirectToAction(nameof(Index));
        }
        private async Task<BulutErpSettingsViewModel> BuildViewModelAsync(BulutErpSettingsInput? inputOverride = null)
        {
            BulutErpSettings? existing = await _repository.GetAsync();
            BulutErpSettingsViewModel vm = new BulutErpSettingsViewModel
            {
                HasExistingSettings = existing is not null,
                LastTestResult = existing?.LastTestResult,
                LastTestedAtUtc = existing?.LastTestedAtUtc,
                LastErrorMessage = existing?.LastErrorMessage
            };
            if (inputOverride is not null)
                vm.Input = inputOverride;
            else if (existing is not null)
            {
                // Tüm alanların şifresi çözülüp forma geri doldruluyor
                // (Username düz, diğerleri view'da type="password" ile maskeli gösterilecek)
                vm.Input = new BulutErpSettingsInput
                {
                    ClientId = _encryptionService.Decrypt(existing.ClientIdEnc),
                    ClientSecret = _encryptionService.Decrypt(existing.ClientSecretEnc),
                    Username = _encryptionService.Decrypt(existing.UsernameEnc),
                    Password = _encryptionService.Decrypt(existing.PasswordEnc),
                    FirmNr = _encryptionService.Decrypt(existing.FirmNrEnc),
                    BaseUrl = _encryptionService.Decrypt(existing.BaseUrlEnc),
                    ServerCode = _encryptionService.Decrypt(existing.ServerCodeEnc)
                };
            }
            return vm;
        }
    }
}