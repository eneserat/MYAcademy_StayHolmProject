using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.ViewComponents.LayoutViewComponents
{
    public class LayoutFeaturedHousesComponentPartial : ViewComponent
    {
        private readonly IHouseService _houseService;

        public LayoutFeaturedHousesComponentPartial(IHouseService houseService)
        {
            _houseService = houseService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _houseService.GetActiveHousesAsync();
            ViewBag.FeaturedHouses = values.Where(x => x.IsFeatured).Take(4).ToList();
            return View();
        }
    }
}
