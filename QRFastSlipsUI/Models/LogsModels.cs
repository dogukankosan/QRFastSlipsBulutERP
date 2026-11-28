namespace QRFastSlipsUI.Models;

public class LogsFilter
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SearchText { get; set; }
    public bool? IsSuccess { get; set; } // null = hepsi, true = başarılı, false = başarısız
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
public class LogsViewModel
{
    public LogsFilter Filter { get; set; } = new();
    public IEnumerable<ProductionSlipLogWithUser> Logs { get; set; } = new List<ProductionSlipLogWithUser>();
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)Filter.PageSize);
}