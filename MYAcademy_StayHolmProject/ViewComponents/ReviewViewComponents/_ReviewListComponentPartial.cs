using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewListComponentPartial:ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewListComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task <IViewComponentResult> InvokeAsync()
        {
            var values = await _reviewService.GetAllReviewsAsync();
            return View(values);
        }
    }
}
