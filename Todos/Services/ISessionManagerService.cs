
using Todos.Models;

namespace Todos.Services
{
    public interface ISessionManagerService
    {
   
        public void Add(string key, object obj, HttpContext context);
        public T Get<T>(string key, HttpContext context);

       
        Todo GetTodoById(int id, HttpContext context);
        void UpdateTodo(Todo updatedTodo, HttpContext context);
    }
}

