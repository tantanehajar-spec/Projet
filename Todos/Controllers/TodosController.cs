
using Microsoft.AspNetCore.Mvc;
using Todos.Enumes;
using Todos.mapers;
using Todos.Models;
using Todos.Services;
using Todos.ViewModels;

namespace Todos.Controllers
{
    public class TodosController : Controller
    {
        private readonly ISessionManagerService session;

        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }

        public IActionResult Index(string filter = "all")
        {
            
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();

    
            if (!string.IsNullOrEmpty(filter) && filter != "all")
            {
                
                switch (filter.ToUpper())
                {
                    case "TODO":
                        list = list.Where(t => t.statut == State.TODO).ToList();
                        break;
                    case "DOING":
                        list = list.Where(t => t.statut == State.DOING).ToList();
                        break;
                    case "DONE":
                        list = list.Where(t => t.statut == State.DONE).ToList();
                        break;
                        
                }
            }

           
            ViewBag.count = list.Count;
            ViewBag.CurrentFilter = filter;
            ViewBag.Todos = list;

            return View();
        }

      
        public IActionResult Add()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }


            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();

          
            Todo todo = Todomaper.GetTodoFromTodoAddVM(vm);

        
            todo.Id = list.Count > 0 ? list.Max(t => t.Id) + 1 : 1;

            
            list.Add(todo);

          
            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }

    
        public IActionResult Edit(int id)
        {
           
            Todo todo = session.GetTodoById(id, HttpContext);

            if (todo == null)
            {
                return NotFound();
            }

            TodoEditVM vm = Todomaper.ToEditVM(todo);
            return View(vm);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TodoEditVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

           
            Todo existingTodo = session.GetTodoById(id, HttpContext);
            if (existingTodo == null)
            {
                return NotFound();
            }

        
            existingTodo.libelle = vm.libelle;
            existingTodo.description = vm.description;
            existingTodo.datalimite = vm.datalimite;

            if (Enum.TryParse<State>(vm.statut, true, out State state))
            {
                existingTodo.statut = state;
            }

            session.UpdateTodo(existingTodo, HttpContext);

            return RedirectToAction(nameof(Index));
        }

       
        public IActionResult Delete(int id)
        {
            Todo todo = session.GetTodoById(id, HttpContext);
            if (todo == null)
            {
                return NotFound();
            }

            return View(todo);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            List<Todo> todos = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();
            Todo todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo != null)
            {
                todos.Remove(todo);
                session.Add("todos", todos, HttpContext);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}