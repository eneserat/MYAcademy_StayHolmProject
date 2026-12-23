using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class LayoutCategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public LayoutCategoryController(ICategoryService categoryService)
        {
           _categoryService = categoryService;
        }

        public async Task <IActionResult> Index()
        {
            var values = await _categoryService.GetActiveCategoriesAsync();
            return View(values);
        }
    }
}
