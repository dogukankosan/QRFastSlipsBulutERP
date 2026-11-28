using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Models;
using QRFastSlipsUI.Services;

namespace QRFastSlipsUI.Controllers
{
    public class QrSlipController : Controller
    {
        private readonly IFastProdSlipService _fastProdSlipService;
        private readonly IProductionSlipLogRepository _logRepository;
        public QrSlipController(
            IFastProdSlipService fastProdSlipService,
            IProductionSlipLogRepository logRepository)
        {
            _fastProdSlipService = fastProdSlipService;
            _logRepository = logRepository;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send([FromBody] QrSlipInput input)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            FastProdSlipResult result;
            try
            {
                result = await _fastProdSlipService.CreateSlipAsync(input);
            }
            catch (Exception ex)
            {
                // Beklenmeyen bir hata olsa bile MUTLAKA loglanıyor ve kullanıcıya düzgün JSON dönüyor
                result = new FastProdSlipResult
                {
                    Success = false,
                    ErrorMessage = $"Beklenmeyen bir hata oluştu: {ex.Message}"
                };
            }
            try
            {
                await _logRepository.InsertAsync(userId, input, result);
            }
            catch
            {
                // Log yazma bile başarısız olursa, kullanıcı en azından sonucu görsün diye burada patlamıyoruz
            }
            if (!result.Success)
                return Json(new { success = false, message = result.ErrorMessage });
            return Json(new
            {
                success = true,
                message = $"Fiş başarıyla gönderildi. Logo Fiş No: {result.LogoSlipNo}",
                slipNo = result.LogoSlipNo
            });
        }
    }
}