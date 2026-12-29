using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.ViewComponents.LayoutViewComponents
{
    public class LayoutHeroSearchComponentPartial : ViewComponent
    {
        private readonly IHouseService _houseService;

        public LayoutHeroSearchComponentPartial(IHouseService houseService)
        {
            _houseService = houseService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var houses = await _houseService.GetActiveHousesAsync();

            var cities = houses
                .Select(x => x.City)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return View(cities);
        }
    }
}