/*using System.ComponentModel.DataAnnotations;

namespace Todos.ViewModels
{
    public class TodoEditVM
    {
       
        public string libelle { get; set; }
       
        public string description { get; set; }
      
        public DateTime datalimite { get; set; }
      
        public string statut { get; set; }

    }
}
*/
using System.ComponentModel.DataAnnotations;

namespace Todos.ViewModels
{
    public class TodoEditVM
    {
        
        public int Id { get; set; }

       
        public string libelle { get; set; }
        public string description { get; set; }
        public DateTime datalimite { get; set; }
        public string statut { get; set; }
    }
}