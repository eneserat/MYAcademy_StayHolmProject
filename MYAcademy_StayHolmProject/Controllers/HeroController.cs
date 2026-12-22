using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Dtos.HeroDtos;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class HeroController : Controller
    {
        private readonly IHeroService _heroService;

        public HeroController(IHeroService heroService)
        {
            _heroService = heroService;
        }

        public async Task <IActionResult> HeroList()
        {
            var values = await _heroService.GetAllHeroAsync();
            return View(values);
        }
        [HttpGet]
        public async Task<IActionResult>CreateHero()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>CreateHero(CreateHeroDto createHeroDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createHeroDto);

            }

            await _heroService.CreateHeroAsync(createHeroDto);

            TempData["Success"] = "Hero başarıyla eklendi.";
            return RedirectToAction("HeroList");
        }
        [HttpGet]
        public async Task<IActionResult>UpdateHero(string id)
        {
            var value = await _heroService.GetByIdHeroAsync(id);
            if (value==null)
            {
                return NotFound();

            }
            var updateHeroDto = new UpdateHeroDto
            {
                HeroId = value.HeroId,
                HeroTitle = value.HeroTitle,
                HeroDescription = value.HeroDescription,
                HeroBackgroundImageUrl = value.HeroBackgroundImageUrl,
                HeroFeaturedHouseId = value.HeroFeaturedHouseId,
                IsActive = value.IsActive,
            };
            return View(updateHeroDto);
        }
        [HttpPost]
        public async Task<IActionResult>UpdateHero(UpdateHeroDto updateHeroDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateHeroDto);

            }
            await _heroService.UpdateHeroAsync(updateHeroDto);
            TempData["Success"] = "Hero Başarıyla Güncellendi";
            return RedirectToAction("HeroList");
        }
    }
}
