using Dapper;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Data;

public class ProductionSlipLogRepository : IProductionSlipLogRepository
{
    private readonly IDbConnectionFactory _factory;
    public ProductionSlipLogRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }
    public async Task<(IEnumerable<ProductionSlipLogWithUser> Items, int TotalCount)> GetPagedAsync(LogsFilter filter)
    {
        using var conn = _factory.CreateConnection();
        List<string> whereClauses = new List<string>();
        DynamicParameters parameters = new DynamicParameters();
        if (filter.FromDate.HasValue)
        {
            whereClauses.Add("l.CreatedAtUtc >= @FromDate");
            parameters.Add("FromDate", filter.FromDate.Value.Date);
        }
        if (filter.ToDate.HasValue)
        {
            whereClauses.Add("l.CreatedAtUtc < @ToDate");
            parameters.Add("ToDate", filter.ToDate.Value.Date.AddDays(1));
        }
        if (filter.IsSuccess.HasValue)
        {
            whereClauses.Add("l.IsSuccess = @IsSuccess");
            parameters.Add("IsSuccess", filter.IsSuccess.Value);
        }
        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            whereClauses.Add("(u.Username LIKE @Search OR l.ItemCode LIKE @Search OR l.Warehouse LIKE @Search OR l.LogoSlipNo LIKE @Search)");
            parameters.Add("Search", $"%{filter.SearchText}%");
        }
        string? whereSql = whereClauses.Count > 0 ? "WHERE " + string.Join(" AND ", whereClauses) : "";
        string? countSql = $@"
        SELECT COUNT(*)
        FROM dbo.ProductionSlipLogs l
        INNER JOIN dbo.Users u ON u.Id = l.UserId
        {whereSql}";
        int totalCount = await conn.QuerySingleAsync<int>(countSql, parameters);
        parameters.Add("Skip", (filter.Page - 1) * filter.PageSize);
        parameters.Add("Take", filter.PageSize);
        string? dataSql = $@"
        SELECT
            l.Id, l.ItemCode, l.Warehouse, l.Quantity, l.IsSuccess,
            l.LogoSlipNo, l.ErrorMessage, l.CreatedAtUtc,
            u.Username
        FROM dbo.ProductionSlipLogs l
        INNER JOIN dbo.Users u ON u.Id = l.UserId
        {whereSql}
        ORDER BY l.CreatedAtUtc DESC
        OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY";
        var items = await conn.QueryAsync<ProductionSlipLogWithUser>(dataSql, parameters);
        return (items, totalCount);
    }
    public async Task<int> CountTodayAsync()
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
        SELECT COUNT(*) FROM dbo.ProductionSlipLogs
        WHERE CAST(CreatedAtUtc AS DATE) = CAST(SYSUTCDATETIME() AS DATE)";
        return await conn.QuerySingleAsync<int>(sql);
    }
    public async Task<int> CountThisMonthAsync()
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
        SELECT COUNT(*) FROM dbo.ProductionSlipLogs
        WHERE YEAR(CreatedAtUtc) = YEAR(SYSUTCDATETIME()) AND MONTH(CreatedAtUtc) = MONTH(SYSUTCDATETIME())";
        return await conn.QuerySingleAsync<int>(sql);
    }
    public async Task<int> CountFailedThisMonthAsync()
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
        SELECT COUNT(*) FROM dbo.ProductionSlipLogs
        WHERE IsSuccess = 0
          AND YEAR(CreatedAtUtc) = YEAR(SYSUTCDATETIME()) AND MONTH(CreatedAtUtc) = MONTH(SYSUTCDATETIME())";
        return await conn.QuerySingleAsync<int>(sql);
    }
    public async Task<IEnumerable<ProductionSlipLogWithUser>> GetRecentAsync(int count)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
        SELECT TOP (@count)
            l.Id, l.ItemCode, l.Warehouse, l.Quantity, l.IsSuccess,
            l.LogoSlipNo, l.ErrorMessage, l.CreatedAtUtc,
            u.Username
        FROM dbo.ProductionSlipLogs l
        INNER JOIN dbo.Users u ON u.Id = l.UserId
        ORDER BY l.CreatedAtUtc DESC";
        return await conn.QueryAsync<ProductionSlipLogWithUser>(sql, new { count });
    }
    public async Task<IEnumerable<ProductionSlipLogWithUser>> GetAllFilteredAsync(LogsFilter filter)
    {
        using var conn = _factory.CreateConnection();
        List<string> whereClauses = new List<string>();
        DynamicParameters parameters = new DynamicParameters();
        if (filter.FromDate.HasValue)
        {
            whereClauses.Add("l.CreatedAtUtc >= @FromDate");
            parameters.Add("FromDate", filter.FromDate.Value.Date);
        }
        if (filter.ToDate.HasValue)
        {
            whereClauses.Add("l.CreatedAtUtc < @ToDate");
            parameters.Add("ToDate", filter.ToDate.Value.Date.AddDays(1));
        }
        if (filter.IsSuccess.HasValue)
        {
            whereClauses.Add("l.IsSuccess = @IsSuccess");
            parameters.Add("IsSuccess", filter.IsSuccess.Value);
        }
        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            whereClauses.Add("(u.Username LIKE @Search OR l.ItemCode LIKE @Search OR l.Warehouse LIKE @Search OR l.LogoSlipNo LIKE @Search)");
            parameters.Add("Search", $"%{filter.SearchText}%");
        }
        string? whereSql = whereClauses.Count > 0 ? "WHERE " + string.Join(" AND ", whereClauses) : "";
        string? sql = $@"
        SELECT
            l.Id, l.ItemCode, l.Warehouse, l.Quantity, l.IsSuccess,
            l.LogoSlipNo, l.ErrorMessage, l.CreatedAtUtc,
            u.Username
        FROM dbo.ProductionSlipLogs l
        INNER JOIN dbo.Users u ON u.Id = l.UserId
        {whereSql}
        ORDER BY l.CreatedAtUtc DESC";
        return await conn.QueryAsync<ProductionSlipLogWithUser>(sql, parameters);
    }
    public async Task InsertAsync(int userId, QrSlipInput input, FastProdSlipResult result)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
            INSERT INTO dbo.ProductionSlipLogs
                (UserId, ItemCode, SlipDate, Warehouse, Quantity, RawQrPayload,
                 IsSuccess, LogoSlipNo, LogoResponseRaw, ErrorMessage, CreatedAtUtc)
            VALUES
                (@UserId, @ItemCode, @SlipDate, @Warehouse, @Quantity, @RawQrPayload,
                 @IsSuccess, @LogoSlipNo, @LogoResponseRaw, @ErrorMessage, SYSUTCDATETIME());";
        await conn.ExecuteAsync(sql, new
        {
            UserId = userId,
            input.ItemCode,
            input.SlipDate,
            input.Warehouse,
            input.Quantity,
            input.RawQrPayload,
            IsSuccess = result.Success,
            LogoSlipNo = result.LogoSlipNo,
            LogoResponseRaw = result.RawResponse,
            ErrorMessage = result.ErrorMessage
        });
    }
}