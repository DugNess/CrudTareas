using CrudTareas.Models;
using CrudTareas.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrudTareas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // todos los endpoints requieren JWT
    public class TareasController : ControllerBase
    {
        private readonly TareaService _service;

        public TareasController(TareaService service)
        {
            _service = service;
        }

        [HttpPost]
        public ActionResult<Tarea> Crear([FromBody] Tarea tarea)
        {
            var nueva = _service.Crear(tarea);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = nueva.Id }, nueva);
        }

        [HttpGet]
        public ActionResult<IEnumerable<Tarea>> ObtenerTodas() =>
            Ok(_service.ObtenerTodas());

        [HttpGet("estatus/{estatus}")]
        public ActionResult<IEnumerable<Tarea>> ObtenerPorEstatus(EstatusTarea estatus) =>
            Ok(_service.ObtenerPorEstatus(estatus));

        [HttpGet("{id}")]
        public ActionResult<Tarea> ObtenerPorId(int id)
        {
            var tarea = _service.ObtenerPorId(id);
            if (tarea is null) return NotFound();
            return Ok(tarea);
        }

        [HttpPut("{id}")]
        public ActionResult<Tarea> Actualizar(int id, [FromBody] Tarea tarea)
        {
            var actualizada = _service.Actualizar(id, tarea);
            if (actualizada is null) return NotFound();
            return Ok(actualizada);
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var eliminado = _service.Eliminar(id);
            if (!eliminado) return NotFound();
            return NoContent();
        }
    }
}
