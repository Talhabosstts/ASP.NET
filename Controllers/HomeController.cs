using Microsoft.AspNetCore.Mvc;

namespace TALHA.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {

            //ViewBag.Id = 101;
            //ViewBag.Name = "TALHA";
            //ViewBag.Email = "talhaqureshi321@gmail.com";


            ViewData["Id"] = 101;
            ViewData["Name"] = "TALHA";
            ViewData["Email"] = "talhaqureshi321@gmail.com";
            return View();
        }
        [Route("/Home/About")]
        public IActionResult About()
        {

            return View();
        }

    }

}


