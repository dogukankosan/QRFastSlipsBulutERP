using System.Text.Json.Serialization;

namespace QRFastSlipsUI.Models;

public class BulutErpDataQueryResponse
{
    [JsonPropertyName("successful")]
    public bool Successful { get; set; }

    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }
}