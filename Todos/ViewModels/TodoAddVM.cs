using System.ComponentModel.DataAnnotations;
using Todos.Enumes;

namespace Todos.ViewModels
{
    public class TodoAddVM
    {
        [Required (ErrorMessage ="le libelle est obligatiore")]
        public string libelle { get; set; }
        [Required]
        public string description{ get; set; }
        [DataType(DataType.Date)]
        public DateTime datalimite { get; set; }
        [Required]
        public State statut { get; set; }

    }
}
