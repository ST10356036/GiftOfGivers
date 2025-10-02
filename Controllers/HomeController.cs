using Microsoft.AspNetCore.Mvc;

namespace GiftOfGivers.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Dashboard() => View();
    }
}
