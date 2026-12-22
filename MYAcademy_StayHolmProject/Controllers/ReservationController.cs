using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Dtos.ReservationDtos;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IHouseService _houseService;

        public ReservationController(IReservationService reservationService, IHouseService houseService)
        {
            _reservationService = reservationService;
            _houseService = houseService;
        }

        public async Task<IActionResult> ReservationList()
        {
            var values = await _reservationService.GetAllReservationsAsync();
            return View(values);
        }
        [HttpGet]
        public ActionResult CreateReservation()
        {
          
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            await _reservationService.CreateReservationAsync(createReservationDto);
            return RedirectToAction("ReservationList");
        }
       
    }
}
