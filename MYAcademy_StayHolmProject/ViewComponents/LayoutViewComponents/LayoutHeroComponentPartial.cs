using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Services.Abstract;
using MYAcademy_StayHolmProject.Services.Concrete;

namespace MYAcademy_StayHolmProject.ViewComponents.LayoutViewComponents
{
    public class LayoutHeroComponentPartial:ViewComponent
    {
        private readonly IHeroService _heroService;

        public LayoutHeroComponentPartial(IHeroService heroService)
        {
            this._heroService = heroService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _heroService.GetAllHeroAsync();

            var activeHeroes = values
                .Where(x => x.IsActive)
                .ToList();

            return View(activeHeroes);
        }
    }
}
