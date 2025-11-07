using CrudTareas.Models;
using CrudTareas.Repositories;

namespace CrudTareas.Services
{
    public class TareaService
    {
        private readonly ITareaRepository _repo;

        public TareaService(ITareaRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Tarea> ObtenerTodas() => _repo.ObtenerTodas();

        public Tarea ObtenerPorId(int id)
        {
            var tarea = _repo.ObtenerPorId(id);
            if (tarea == null)
                throw new KeyNotFoundException($"No se encontró la tarea con Id {id}"); //  404

            return tarea;
        }

        public IEnumerable<Tarea> ObtenerPorEstatus(EstatusTarea estatus) =>
            _repo.ObtenerPorEstatus(estatus);

        public Tarea Crear(Tarea tarea) => _repo.Crear(tarea);

        public Tarea Actualizar(int id, Tarea tarea)
        {
            var existente = _repo.ObtenerPorId(id);
            if (existente == null)
                throw new KeyNotFoundException($"No se encontró la tarea con Id {id} para actualizar");

            return _repo.Actualizar(id, tarea);
        }

        public bool Eliminar(int id)
        {
            var eliminado = _repo.Eliminar(id);
            if (!eliminado)
                throw new KeyNotFoundException($"No se encontró la tarea con Id {id} para eliminar");

            return true;
        }
    }
}
