using System.Xml.Linq;
using Dapper;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Data.SqlClient;

namespace QRFastSlipsUI.Services;

public class DapperXmlKeyRepository : IXmlRepository
{
    private readonly string _connectionString;

    public DapperXmlKeyRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public IReadOnlyCollection<XElement> GetAllElements()
    {
        using SqlConnection conn = new SqlConnection(_connectionString);
        var rows = conn.Query<string>("SELECT XmlData FROM dbo.DataProtectionKeys").ToList();
        return rows.Select(XElement.Parse).ToList();
    }
    public void StoreElement(XElement element, string friendlyName)
    {
        using SqlConnection conn = new SqlConnection(_connectionString);
        // Data Protection API'nin verdiği <key id="..."> değerini "FriendlyName" olarak kullanıyoruz.
        // Aynı id ile tekrar çağrılırsa (örn. anahtar revoke edildiğinde içerik güncellenir),
        // yeni satır eklemek yerine mevcut satırı güncelliyoruz.
        var existing = conn.QuerySingleOrDefault<int?>(
            "SELECT Id FROM dbo.DataProtectionKeys WHERE FriendlyName = @friendlyName",
            new { friendlyName });
        string? xml = element.ToString(SaveOptions.DisableFormatting);
        if (existing.HasValue)
        {
            conn.Execute(
                "UPDATE dbo.DataProtectionKeys SET XmlData = @xml WHERE Id = @id",
                new { xml, id = existing.Value });
        }
        else
        {
            conn.Execute(
                "INSERT INTO dbo.DataProtectionKeys (FriendlyName, XmlData, CreatedAtUtc) VALUES (@friendlyName, @xml, SYSUTCDATETIME())",
                new { friendlyName, xml });
        }
    }
}