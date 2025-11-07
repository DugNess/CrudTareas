using CrudTareas.Data;
using CrudTareas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudTareas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocentesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DocentesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Docente>> CrearDocente(Docente docente)
        {
            _context.Docentes.Add(docente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(ObtenerDocente), new { id = docente.Id }, docente);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Docente>> ObtenerDocente(int id)
        {
            var docente = await _context.Docentes.Include(d => d.Usuarios).FirstOrDefaultAsync(d => d.Id == id);
            if (docente == null) return NotFound();
            return docente;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Docente>>> ObtenerTodos()
        {
            return await _context.Docentes.Include(d => d.Usuarios).ToListAsync();
        }
    }
}
