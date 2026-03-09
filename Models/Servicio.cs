using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MelvinMetalesMecanica.Models
{
    [Table("Servicios")]
    public class Servicio
    {
        [Key]
        [Column("id_servicio")]
        public int IdServicio { get; set; }

        [Column("nombre_servicio")]
        public string NombreServicio { get; set; }

        [Column("descripcion")]
        public string Descripcion { get; set; }

        [Column("duracion_minutos")]
        public int DuracionMinutos { get; set; }

        [Column("costo")]
        public decimal Costo { get; set; }

        [Column("estado")]
        public string Estado { get; set; }
    }
}
