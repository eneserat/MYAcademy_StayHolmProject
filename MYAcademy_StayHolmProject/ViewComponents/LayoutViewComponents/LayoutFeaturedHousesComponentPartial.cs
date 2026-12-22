using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayHolmProject.ViewComponents.LayoutViewComponents
{
    public class LayoutFeaturedHousesComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
