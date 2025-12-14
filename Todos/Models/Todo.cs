/*using System.ComponentModel.DataAnnotations;
using Todos.Enumes;
using Todos.ViewModels;

namespace Todos.Models
{
    public class Todo
    {
        public string libelle { get; set; }
        public string description{ get; set; }


        public DateTime datalimite { get; set; }
     
        public State statut { get; set; }
      

    }
}
*/
using System.ComponentModel.DataAnnotations;
using Todos.Enumes;
using Todos.ViewModels;

namespace Todos.Models
{
    public class Todo
    {
        
        public int Id { get; set; }

        public string libelle { get; set; }
        public string description { get; set; }
        public DateTime datalimite { get; set; }
        public State statut { get; set; }
    }
}

