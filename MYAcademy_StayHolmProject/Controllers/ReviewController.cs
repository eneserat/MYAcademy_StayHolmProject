using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Dtos.ReviewDtos;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;


        public ReviewController(IReviewService reviewService, IHouseService houseService)
        {
            _reviewService = reviewService;
            _houseService = houseService;
        }

        public IActionResult ReviewList()
        {
            var values = _reviewService.GetAllReviewsAsync().Result;

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreateReview()
        {

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            var values = await _houseService.GetAllHousesAsync();
            var value = values.FirstOrDefault(v => v.HouseId == createReviewDto.HouseId);
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");

        }

    }

}