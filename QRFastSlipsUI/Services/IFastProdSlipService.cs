using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Services;

public interface IFastProdSlipService
{
    Task<FastProdSlipResult> CreateSlipAsync(QrSlipInput input);
}