using System.Text;
using System.Text.Json;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Services;

public class BulutErpConnectionService : IBulutErpConnectionService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<BulutErpConnectionService> _logger;
    private const string IdmBaseUrl = "https://idm.logo.cloud";
    private const string TokenPath = "/legacy/sts/api/oauth/token";

    public BulutErpConnectionService(
        IHttpClientFactory httpClientFactory,
        ILogger<BulutErpConnectionService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }
    public async Task<BulutErpTestResult> TestConnectionAsync(BulutErpSettingsInput input)
    {
        try
        {
            HttpClient? tokenClient = _httpClientFactory.CreateClient("BulutErpIdm");
            tokenClient.BaseAddress = new Uri(IdmBaseUrl);
            Dictionary<string, string> formData = new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["username"] = input.Username,
                ["password"] = input.Password,
                ["client_id"] = input.ClientId,
                ["client_secret"] = input.ClientSecret,
                ["lang"] = "TRTR"
            };
            FormUrlEncodedContent tokenContent = new FormUrlEncodedContent(formData);
            HttpResponseMessage? tokenResponse = await tokenClient.PostAsync(TokenPath, tokenContent);
            if (!tokenResponse.IsSuccessStatusCode)
            {
                string? errorBody = await tokenResponse.Content.ReadAsStringAsync();
                _logger.LogWarning("BulutERP token alma başarısız: {StatusCode} - {Body}",
                    tokenResponse.StatusCode, errorBody);
                return new BulutErpTestResult
                {
                    Success = false,
                    ErrorMessage = $"Token alınamadı ({tokenResponse.StatusCode}): {errorBody}"
                };
            }
            string? tokenJson = await tokenResponse.Content.ReadAsStringAsync();
            BulutErpTokenResponse? tokenData = JsonSerializer.Deserialize<BulutErpTokenResponse>(tokenJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (string.IsNullOrEmpty(tokenData?.AccessToken))
            {
                return new BulutErpTestResult
                {
                    Success = false,
                    ErrorMessage = "Token cevabı boş döndü."
                };
            }
            // --- Firma No / Server Kodu / BaseURL doğrulaması: gerçek bir firma-bazlı tabloya sorgu at ---
            HttpClient? apiClient = _httpClientFactory.CreateClient("BulutErpApi");
            apiClient.BaseAddress = new Uri(input.BaseUrl.TrimEnd('/'));         
            string? queryPath = $"/{input.ServerCode.Trim('/')}/logo/restservices/rest/dataQuery/executeSelectQuery";
            var queryBody = new
            {
                querySqlText = "SELECT CODE FROM U_$V(firm)_ARPS",
                dataQueryParams = JsonSerializer.Serialize(new { firm = input.FirmNr }),
                jsonFormat = 1,
                maxCount = 1
            };
            HttpRequestMessage? queryRequest = new HttpRequestMessage(HttpMethod.Post, queryPath)
            {
                Content = new StringContent(JsonSerializer.Serialize(queryBody), Encoding.UTF8, "application/json")
            };
            queryRequest.Headers.Add("access-token", tokenData.AccessToken);
            HttpResponseMessage? queryResponse = await apiClient.SendAsync(queryRequest);
            if (!queryResponse.IsSuccessStatusCode)
            {
                var queryErrorBody = await queryResponse.Content.ReadAsStringAsync();
                return new BulutErpTestResult
                {
                    Success = false,
                    ErrorMessage = $"Firma No / Server Kodu / BaseURL doğrulanamadı ({queryResponse.StatusCode}): {queryErrorBody}"
                };
            }
            string? queryJson = await queryResponse.Content.ReadAsStringAsync();
            BulutErpDataQueryResponse? queryData = JsonSerializer.Deserialize<BulutErpDataQueryResponse>(queryJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (queryData is null || !queryData.Successful)
            {
                return new BulutErpTestResult
                {
                    Success = false,
                    ErrorMessage = $"Firma No hatalı ya da erişim yok: {queryData?.ErrorMessage ?? "Bilinmeyen hata"}"
                };
            }
            DateTime? expiresAt = tokenData.ExpireDate?.ToUniversalTime()
                ?? DateTime.UtcNow.AddSeconds(tokenData.ExpiresIn ?? 3600);
            return new BulutErpTestResult
            {
                Success = true,
                AccessToken = tokenData.AccessToken,
                RefreshToken = tokenData.RefreshToken,
                ExpiresAtUtc = expiresAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BulutERP bağlantı testi sırasında hata");
            return new BulutErpTestResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }
}