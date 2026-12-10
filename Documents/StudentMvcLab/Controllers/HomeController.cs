using Microsoft.AspNetCore.Mvc;

namespace StudentMvcLab.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => Content("An error occurred.");
    }
}
