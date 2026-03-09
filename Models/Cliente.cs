using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MelvinMetalesMecanica.Models
{
        [Table("Clientes")]
        public class Cliente
        {
            [Key]
            [Column("id_cliente")]
            public int IdCliente { get; set; }

            [Column("identificacion")]
            public string Identificacion { get; set; }

            [Column("nombre_completo")]
            public string NombreCompleto { get; set; }

            [Column("telefono")]
            public string Telefono { get; set; }

            [Column("correo")]
            public string Correo { get; set; }
        }
}