using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _dashboardService.GetDashboardDataAsync();

            return View(values);
        }
    }
}
