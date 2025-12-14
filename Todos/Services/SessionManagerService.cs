
using System.Collections.Generic;
using System.Text.Json;
using Todos.Models;

namespace Todos.Services
{
    public class SessionManagerService : ISessionManagerService
    {
      
        public void Add(string key, object obj, HttpContext context)
        {
            String chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);
        }
        public T Get<T>(string key, HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }

        
        public Todo GetTodoById(int id, HttpContext context)
        {
            List<Todo> todos = Get<List<Todo>>("todos", context) ?? new List<Todo>();
            return todos.FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTodo(Todo updatedTodo, HttpContext context)
        {
            List<Todo> todos = Get<List<Todo>>("todos", context) ?? new List<Todo>();
            var todo = todos.FirstOrDefault(t => t.Id == updatedTodo.Id);

            if (todo != null)
            {
                todo.libelle = updatedTodo.libelle;
                todo.description = updatedTodo.description;
                todo.datalimite = updatedTodo.datalimite;
                todo.statut = updatedTodo.statut;

                Add("todos", todos, context);
            }
        }
    }
}