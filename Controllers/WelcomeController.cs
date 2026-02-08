using Microsoft.AspNetCore.Mvc;

namespace baibuoi4.Controllers
{
    public class WelcomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Route("hello")]
        public IActionResult Hello()
        {
            return View();
        }
    }
}
