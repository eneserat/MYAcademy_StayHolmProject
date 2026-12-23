using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class LayoutHouseController : Controller
    {
        private readonly IHouseService _houseService;

        public LayoutHouseController(IHouseService houseService)
        {
            this._houseService = houseService;
        }

        public async Task <IActionResult> Index()
        {
            var values = await _houseService.GetActiveHousesAsync();
            return View(values);
        }
    }
}
