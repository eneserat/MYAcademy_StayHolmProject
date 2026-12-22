using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayHolmProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewStyleComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
