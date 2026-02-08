using Microsoft.AspNetCore.Mvc;
using baibuoi4.Models;

namespace baibuoi4.Controllers
{
    public class ActorController : Controller
    {
        public IActionResult Index()
        {
            var actors = new List<Actor>()
            {
                new Actor { Name="Phuong Anh Dao", Height=160, Role="Mai"},
                new Actor { Name="Tuan Tran", Height=170, Role="Duong (sau)"},
                new Actor { Name="Tran Thanh", Height=150, Role="Ong Hoang"}
            };

            return View(actors);
        }
    }
}
