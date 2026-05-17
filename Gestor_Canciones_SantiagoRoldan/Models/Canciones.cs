using System.ComponentModel.DataAnnotations;

namespace Gestor_Canciones_SantiagoRoldan.Models
{
    public class Canciones
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Artista es obligatorio")]
        public string Artista { get; set; }

        [Required(ErrorMessage = "El campo Fecha de Lanzamiento es obligatorio")]
        [DataType(DataType.Date)]
        public DateTime FechaLanzamiento { get; set; }

        public bool Explicita { get; set; }
    }
}
