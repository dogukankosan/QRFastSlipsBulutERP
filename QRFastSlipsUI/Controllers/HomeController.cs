using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductionSlipLogRepository _slipLogRepository;
        private readonly IUserRepository _userRepository;   // <-- düzeltildi
        public HomeController(
      ILogger<HomeController> logger,
      IProductionSlipLogRepository slipLogRepository,
      IUserRepository userRepository)
        {
            _logger = logger;
            _slipLogRepository = slipLogRepository;
            _userRepository = userRepository;
        }
        public async Task<IActionResult> Index()
        {
            var allUsers = await _userRepository.GetAllAsync();
            DashboardViewModel vm = new DashboardViewModel
            {
                SlipsToday = await _slipLogRepository.CountTodayAsync(),
                SlipsThisMonth = await _slipLogRepository.CountThisMonthAsync(),
                FailedThisMonth = await _slipLogRepository.CountFailedThisMonthAsync(),
                ActiveUserCount = allUsers.Count(u => u.IsActive),
                RecentSlips = await _slipLogRepository.GetRecentAsync(8)
            };
            return View(vm);
        }
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? id = null)
        {
            if (id == 404)
            {
                return View("NotFound");
            }
            ErrorViewModel model = new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };
            return View(model);
        }
    }
}