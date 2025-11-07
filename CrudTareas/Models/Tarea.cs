namespace CrudTareas.Models
{
    public enum EstatusTarea
    {
        Pendiente,
        EnProgreso,
        Completada
    }

    public class Tarea
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public EstatusTarea Estatus { get; set; } = EstatusTarea.Pendiente;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
