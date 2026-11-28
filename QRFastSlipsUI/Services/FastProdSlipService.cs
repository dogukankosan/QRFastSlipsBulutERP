using System.Text;
using System.Text.Json;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Services;

public class FastProdSlipService : IFastProdSlipService
{
    private readonly IBulutErpSettingsRepository _settingsRepository;
    private readonly IEncryptionService _encryptionService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<FastProdSlipService> _logger;

    private const string IdmBaseUrl = "https://idm.logo.cloud";
    private const string TokenPath = "/legacy/sts/api/oauth/token";

    // Aynı anda birden fazla kullanıcı token süresi dolmuşken istek atarsa,
    // hepsi aynı anda Logo'ya token isteği atmasın diye tek kilit.
    // static olması şart: tüm istekler (farklı Scoped servis örnekleri olsa da) aynı kilidi paylaşsın.
    private static readonly SemaphoreSlim _tokenRefreshLock = new(1, 1);

    public FastProdSlipService(
        IBulutErpSettingsRepository settingsRepository,
        IEncryptionService encryptionService,
        IHttpClientFactory httpClientFactory,
        ILogger<FastProdSlipService> logger)
    {
        _settingsRepository = settingsRepository;
        _encryptionService = encryptionService;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }
    public async Task<FastProdSlipResult> CreateSlipAsync(QrSlipInput input)
    {
        BulutErpSettings? settings = await _settingsRepository.GetAsync();
        if (settings is null)
        {
            return new FastProdSlipResult
            {
                Success = false,
                ErrorMessage = "Logo bağlantı ayarları henüz yapılandırılmamış. Lütfen bir yönetici ile iletişime geçin."
            };
        }
        string? baseUrl = _encryptionService.Decrypt(settings.BaseUrlEnc);
        string? serverCode = _encryptionService.Decrypt(settings.ServerCodeEnc);
        string? firmNr = _encryptionService.Decrypt(settings.FirmNrEnc);
        string? accessToken = settings.AccessTokenEnc is not null
            ? _encryptionService.Decrypt(settings.AccessTokenEnc)
            : null;
        bool isExpired = string.IsNullOrEmpty(accessToken) ||
            !settings.TokenExpiresAtUtc.HasValue ||
            settings.TokenExpiresAtUtc.Value <= DateTime.UtcNow.AddMinutes(2);
        if (isExpired)
        {
            // --- Kilit: aynı anda sadece bir istek token yenilesin, diğerleri sırasını bekler ---
            await _tokenRefreshLock.WaitAsync();
            try
            {
                // Kilide girdikten sonra tekrar kontrol et - biz beklerken başka bir istek
                // zaten yenilemiş olabilir, gereksiz ikinci bir token isteği atmayalım
                settings = await _settingsRepository.GetAsync();
                if (settings is null)
                {
                    return new FastProdSlipResult
                    {
                        Success = false,
                        ErrorMessage = "Logo bağlantı ayarları bulunamadı."
                    };
                }
                accessToken = settings.AccessTokenEnc is not null
                    ? _encryptionService.Decrypt(settings.AccessTokenEnc)
                    : null;
                bool stillExpired = string.IsNullOrEmpty(accessToken) ||
                    !settings.TokenExpiresAtUtc.HasValue ||
                    settings.TokenExpiresAtUtc.Value <= DateTime.UtcNow.AddMinutes(2);
                if (stillExpired)
                {
                    var refreshed = await RefreshTokenAsync(settings);
                    if (!refreshed.Success)
                    {
                        return new FastProdSlipResult
                        {
                            Success = false,
                            ErrorMessage = $"Token yenilenemedi: {refreshed.ErrorMessage}"
                        };
                    }
                    accessToken = refreshed.AccessToken;
                }
            }
            finally
            {
                _tokenRefreshLock.Release();
            }
        }
        // --- Fiş oluşturma isteği ---
        HttpClient? apiClient = _httpClientFactory.CreateClient("BulutErpApi");
        apiClient.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
        string? createPath = $"/{serverCode.Trim('/')}/logo/restservices/rest/v2.0/fastprodslips/create";
        var body = new
        {
            type = 1,
            itemCode = input.ItemCode,
            quantity = input.Quantity,
            warehouse = input.Warehouse,
            transactions = new[]
            {
                new
                {
                    itemCode = input.ItemCode,
                    quantity = input.Quantity,
                    totalQuantity = input.Quantity,
                    warehouse = input.Warehouse,
                    serializeNulls = false
                }
            },
            serializeNulls = false
        };
        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, createPath)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        request.Headers.Add("access-token", accessToken);
        request.Headers.Add("firm", firmNr);
        request.Headers.Add("lang", "TRTR");
        try
        {
            HttpResponseMessage? response = await apiClient.SendAsync(request);
            string? responseBody = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Fiş oluşturma başarısız: {StatusCode} - {Body}", response.StatusCode, responseBody);
                return new FastProdSlipResult
                {
                    Success = false,
                    RawResponse = responseBody,
                    ErrorMessage = $"Logo hata döndürdü ({response.StatusCode}): {responseBody}"
                };
            }
            using JsonDocument? doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;
            string? slipNo = root.TryGetProperty("code", out var codeEl) ? codeEl.GetString() : null;
            return new FastProdSlipResult
            {
                Success = true,
                LogoSlipNo = slipNo,
                RawResponse = responseBody
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fiş oluşturma sırasında hata");
            return new FastProdSlipResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }
    private async Task<(bool Success, string? AccessToken, string? ErrorMessage)> RefreshTokenAsync(Models.BulutErpSettings settings)
    {
        string? clientId = _encryptionService.Decrypt(settings.ClientIdEnc);
        string? clientSecret = _encryptionService.Decrypt(settings.ClientSecretEnc);
        string? username = _encryptionService.Decrypt(settings.UsernameEnc);
        string? password = _encryptionService.Decrypt(settings.PasswordEnc);
        HttpClient? tokenClient = _httpClientFactory.CreateClient("BulutErpIdm");
        tokenClient.BaseAddress = new Uri(IdmBaseUrl);
        Dictionary<string, string> formData = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["username"] = username,
            ["password"] = password,
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
            ["lang"] = "TRTR"
        };
        try
        {
            HttpResponseMessage? tokenResponse = await tokenClient.PostAsync(TokenPath, new FormUrlEncodedContent(formData));
            if (!tokenResponse.IsSuccessStatusCode)
            {
                string? errorBody = await tokenResponse.Content.ReadAsStringAsync();
                _logger.LogWarning("Token yenileme başarısız: {StatusCode} - {Body}", tokenResponse.StatusCode, errorBody);
                return (false, null, $"Token alınamadı ({tokenResponse.StatusCode}): {errorBody}");
            }
            string? tokenJson = await tokenResponse.Content.ReadAsStringAsync();
            BulutErpTokenResponse? tokenData = JsonSerializer.Deserialize<BulutErpTokenResponse>(tokenJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (string.IsNullOrEmpty(tokenData?.AccessToken))
            {
                return (false, null, "Token cevabı boş döndü.");
            }
            DateTime? expiresAt = tokenData.ExpireDate?.ToUniversalTime()
                ?? DateTime.UtcNow.AddSeconds(tokenData.ExpiresIn ?? 3600);
            await _settingsRepository.UpdateTestResultAsync(
                isSuccess: true,
                accessTokenEnc: _encryptionService.Encrypt(tokenData.AccessToken),
                expiresAtUtc: expiresAt,
                errorMessage: null);
            return (true, tokenData.AccessToken, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token yenileme sırasında beklenmeyen hata");
            return (false, null, ex.Message);
        }
    }
}