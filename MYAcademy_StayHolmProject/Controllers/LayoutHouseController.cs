using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Dtos.HouseDtos;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class LayoutHouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly IReservationService _reservationService;

        public LayoutHouseController(IHouseService houseService, IReservationService reservationService)
        {
            this._houseService = houseService;
            _reservationService = reservationService;
        }

        public async Task <IActionResult> Index()
        {
            var values = await _houseService.GetActiveHousesAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> Search(HouseSearchDto search)
        {
            search ??= new HouseSearchDto();
            ViewData["Search"] = search;

            if (!ModelState.IsValid)
            {
                return View(new List<ResultHouseDto>());
            }

            var unavailableHouseIds = search.HasDates
                ? await _reservationService.GetReservedHouseIdsAsync(search.CheckIn!.Value.Date, search.CheckOut!.Value.Date)
                : new List<string>();

            var values = await _houseService.SearchHousesAsync(search, unavailableHouseIds);
            return View(values);
        }
    }
}
