/*using Todos.Models;
using Todos.ViewModels;

namespace Todos.mapers
{
    public class Todomaper
    {


        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            Todo todo = new Todo();
            todo.libelle = vm.libelle;
            todo.description = vm.description;
            todo.datalimite= vm.datalimite;
            todo.statut = vm.statut;
            return todo;

        }

       
    }
}
*/
using Todos.Enumes;
using Todos.Models;
using Todos.ViewModels;

namespace Todos.mapers
{
    public static class Todomaper
    {
        // الدالة القديمة تبقى كما هي 👇
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            return new Todo
            {
                libelle = vm.libelle,
                description = vm.description,
                datalimite = vm.datalimite,
                statut = vm.statut
            };
        }

        // ⭐ أضف هذه الدالة الجديدة
        public static TodoEditVM ToEditVM(Todo todo)
        {
            return new TodoEditVM
            {
                Id = todo.Id, // مهم!
                libelle = todo.libelle,
                description = todo.description,
                datalimite = todo.datalimite,
                statut = todo.statut.ToString() // تحويل State إلى string
            };
        }

        // ⭐ اختياري: دالة للتحديث (مفيدة في المستقبل)
        public static void UpdateTodoFromVM(Todo todo, TodoEditVM vm)
        {
            todo.libelle = vm.libelle;
            todo.description = vm.description;
            todo.datalimite = vm.datalimite;

            if (Enum.TryParse<State>(vm.statut, true, out State state))
                todo.statut = state;
        }
    }
}