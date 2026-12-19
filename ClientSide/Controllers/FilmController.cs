using Microsoft.AspNetCore.Mvc;

namespace ClientSide.Controllers
{
    public class FilmController : Controller
    {
        [HttpGet]
        public IActionResult Films()
        {
            return View();
        }
    }
}
