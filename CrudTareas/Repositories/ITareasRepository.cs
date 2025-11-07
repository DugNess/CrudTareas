using CrudTareas.Models;

namespace CrudTareas.Repositories
{
    public interface ITareaRepository
    {
        // Crear una nueva tarea
        Tarea Crear(Tarea tarea);

        // Obtener todas las tareas
        IEnumerable<Tarea> ObtenerTodas();

        // Obtener tareas por estatus
        IEnumerable<Tarea> ObtenerPorEstatus(EstatusTarea estatus);

        // Obtener tarea por id
        Tarea? ObtenerPorId(int id);

        // Eliminar tarea
        bool Eliminar(int id);

        // Actualizar tarea
        Tarea? Actualizar(int id, Tarea tarea);
    }
}
