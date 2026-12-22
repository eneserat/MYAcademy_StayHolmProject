using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayHolmProject.ViewComponents.LayoutViewComponents
{
    public class LayoutHeroSearchComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
