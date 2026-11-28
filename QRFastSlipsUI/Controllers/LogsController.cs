using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LogsController : Controller
    {
        private readonly IProductionSlipLogRepository _logRepository;
        public LogsController(IProductionSlipLogRepository logRepository)
        {
            _logRepository = logRepository;
        }
        [HttpGet]
        public async Task<IActionResult> Export(LogsFilter filter)
        {
            var items = await _logRepository.GetAllFilteredAsync(filter);
            using XLWorkbook workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Loglar");
            string[] headers = new[] { "Kullanıcı", "Malzeme Kodu", "Ambar", "Miktar", "Durum", "Logo Fiş No", "Hata Mesajı", "Tarih" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
                ws.Cell(1, i + 1).Style.Font.Bold = true;
            }
            int row = 2;
            foreach (ProductionSlipLogWithUser log in items)
            {
                ws.Cell(row, 1).Value = log.Username;
                ws.Cell(row, 2).Value = log.ItemCode;
                ws.Cell(row, 3).Value = log.Warehouse;
                ws.Cell(row, 4).Value = log.Quantity;
                ws.Cell(row, 5).Value = log.IsSuccess ? "Başarılı" : "Başarısız";
                ws.Cell(row, 6).Value = log.LogoSlipNo ?? "-";
                ws.Cell(row, 7).Value = log.ErrorMessage ?? "-";
                ws.Cell(row, 8).Value = log.CreatedAtUtc.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                row++;
            }
            ws.Columns().AdjustToContents();
            using MemoryStream stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            string? fileName = $"islem_loglari_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        public async Task<IActionResult> Index(LogsFilter filter)
        {
            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize is < 5 or > 200) filter.PageSize = 25;
            var (items, totalCount) = await _logRepository.GetPagedAsync(filter);
            LogsViewModel vm = new LogsViewModel
            {
                Filter = filter,
                Logs = items,
                TotalCount = totalCount
            };
            return View(vm);
        }
    }
}