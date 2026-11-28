using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Data;
public interface IProductionSlipLogRepository
{
    Task InsertAsync(int userId, QrSlipInput input, FastProdSlipResult result);
    Task<int> CountTodayAsync();
    Task<int> CountThisMonthAsync();
    Task<int> CountFailedThisMonthAsync();
    Task<IEnumerable<ProductionSlipLogWithUser>> GetRecentAsync(int count);
    Task<(IEnumerable<ProductionSlipLogWithUser> Items, int TotalCount)> GetPagedAsync(LogsFilter filter); Task<IEnumerable<ProductionSlipLogWithUser>> GetAllFilteredAsync(LogsFilter filter);
}