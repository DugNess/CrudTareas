using System.ComponentModel.DataAnnotations;

namespace CrudTareas.Models
{
    public class LoginRequest
    {
        [Required]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        public string Contrasena { get; set; } = string.Empty;
    }
}
