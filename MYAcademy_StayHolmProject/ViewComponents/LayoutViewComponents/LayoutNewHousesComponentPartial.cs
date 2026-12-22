using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayHolmProject.ViewComponents.LayoutViewComponents
{
    public class LayoutNewHousesComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
