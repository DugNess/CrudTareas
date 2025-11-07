using CrudTareas.Models;

namespace CrudTareas.Repositories
{
    public class TareaRepository : ITareaRepository
    {
        private readonly List<Tarea> _tareas = new();
        private int _idCounter = 1;

        // Crear tarea
        public Tarea Crear(Tarea tarea)
        {
            tarea.Id = _idCounter++;
            _tareas.Add(tarea);
            return tarea;
        }

        // Obtener todas las tareas
        public IEnumerable<Tarea> ObtenerTodas() => _tareas;

        // Obtener tareas por estatus
        public IEnumerable<Tarea> ObtenerPorEstatus(EstatusTarea estatus) =>
            _tareas.Where(t => t.Estatus == estatus);

        // Obtener tarea por id
        public Tarea? ObtenerPorId(int id) =>
            _tareas.FirstOrDefault(t => t.Id == id);

        // Eliminar tarea
        public bool Eliminar(int id)
        {
            var tarea = ObtenerPorId(id);
            if (tarea is null) return false;
            _tareas.Remove(tarea);
            return true;
        }

        //  Actualizar tarea
        public Tarea? Actualizar(int id, Tarea tarea)
        {
            var existente = ObtenerPorId(id);
            if (existente is null) return null;

            existente.Titulo = tarea.Titulo;
            existente.Descripcion = tarea.Descripcion;
            existente.Estatus = tarea.Estatus;

            return existente;
        }
    }
}
