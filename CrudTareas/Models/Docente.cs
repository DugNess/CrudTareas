using System.ComponentModel.DataAnnotations;

namespace CrudTareas.Models
{
    public class Docente
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        public string? Apellidos { get; set; }

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
