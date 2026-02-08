using Microsoft.AspNetCore.Mvc;
using baibuoi4.Models;
using System.Collections.Generic;
using System.Linq;

namespace baibuoi4.Controllers
{
    public class TodoController : Controller
    {
        static List<Todo> todos = new List<Todo>()
        {
            new Todo{ Id=1, Title="Đi chợ", IsDone=true},
            new Todo{ Id=2, Title="Chơi thể thao", IsDone=false},
            new Todo{ Id=3, Title="Chơi game", IsDone=false},
            new Todo{ Id=4, Title="Học bài", IsDone=true}
        };

        
        public IActionResult Index()
        {
            return View(todos);
        }

                public IActionResult Details(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            return View(todo);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Todo model)
        {
            model.Id = todos.Max(x => x.Id) + 1;
            todos.Add(model);

            return RedirectToAction("Index");
        }

        
        public IActionResult Edit(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(Todo model)
        {
            var todo = todos.FirstOrDefault(x => x.Id == model.Id);
            if (todo != null)
            {
                todo.Title = model.Title;
                todo.IsDone = model.IsDone;
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            return View(todo);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            if (todo != null)
            {
                todos.Remove(todo);
            }

            return RedirectToAction("Index");
        }
    }
}
