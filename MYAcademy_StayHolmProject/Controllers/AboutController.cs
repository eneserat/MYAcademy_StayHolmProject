using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Dtos.AboutDtos;
using MYAcademy_StayHolmProject.Services.Abstract;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }

        public async Task <IActionResult> AboutList()
        {
            var value = await _aboutService.GetAboutAsync();
            if (value==null)
            {
                return RedirectToAction("CreateAbout");

            }
            return RedirectToAction("UpdateAbout", new { id = value.AboutId });

            /* Sayfa yok aq dikkat et */
        }
        [HttpGet]
        public IActionResult CreateAbout()
        {
            return View();
        }
        [HttpPost]
        public async Task <IActionResult> CreateAbout(CreateAboutDto createAboutDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createAboutDto);

            }
            await _aboutService.CreateAboutAsync(createAboutDto);
            TempData["Success"] = "Hakkımızda İçeriği Başarıyla Oluşturuldu";
            return RedirectToAction("AboutList"); 
        }
    }
}
