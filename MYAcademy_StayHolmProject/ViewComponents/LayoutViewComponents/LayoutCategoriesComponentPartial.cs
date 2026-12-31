using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.ViewComponents.LayoutViewComponents
{
    public class LayoutCategoriesComponentPartial : ViewComponent
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;

        public LayoutCategoriesComponentPartial(
            ICategoryService categoryService,
            IHouseService houseService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var houses = await _houseService.GetActiveHousesAsync();
            ViewBag.Categories = categories
                .Where(x => x.IsActive)
                .Select(category => new
                {
                    category.CategoryId,
                    category.CategoryName,
                    category.CategoryIcon,
                    HouseCount = houses.Count(h => h.CategoryId == category.CategoryId)
                })
                .Take(9)
                .ToList();

            return View();
        }
    }
}