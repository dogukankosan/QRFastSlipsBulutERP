namespace QRFastSlipsUI.Models;

public class ProductionSlipLogWithUser
{
    public long Id { get; set; }
    public string ItemCode { get; set; } = default!;
    public string Warehouse { get; set; } = default!;
    public decimal Quantity { get; set; }
    public bool IsSuccess { get; set; }
    public string? LogoSlipNo { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Username { get; set; } = default!;
}

public class DashboardViewModel
{
    public int SlipsToday { get; set; }
    public int SlipsThisMonth { get; set; }
    public int FailedThisMonth { get; set; }
    public int ActiveUserCount { get; set; }
    public IEnumerable<ProductionSlipLogWithUser> RecentSlips { get; set; } = new List<ProductionSlipLogWithUser>();
}