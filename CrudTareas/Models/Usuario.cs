using System.ComponentModel.DataAnnotations;

namespace CrudTareas.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        public string Contrasena { get; set; } = string.Empty;

        public string NombreCompleto { get; set; } = string.Empty;

        public int? DocenteId { get; set; }
        public Docente? Docente { get; set; }
    }
}
