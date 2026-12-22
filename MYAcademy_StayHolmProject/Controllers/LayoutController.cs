using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayHolmProject.Settings;

namespace MYAcademy_StayHolmProject.Controllers
{
    public class LayoutController : Controller
    {
      

     

        public IActionResult Index()
        {
            return View("~/Views/Shared/Layout/Index.cshtml");
        }
    }
}
