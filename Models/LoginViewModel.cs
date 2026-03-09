using System.ComponentModel.DataAnnotations;

namespace MelvinMetalesMecanica.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Correo { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
