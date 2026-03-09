using System.ComponentModel.DataAnnotations;

namespace MelvinMetalesMecanica.Models
{
    public class RegistroViewModel
    {
        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Correo { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string Rol { get; set; } 
    }
}
