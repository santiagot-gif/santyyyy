using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Perfil.back.Data;
using Perfil.back.Models;

namespace Perfil.Back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComentarioController : ControllerBase
    {
        private readonly CarlosSantiagoContext _context;

        public ComentarioController(CarlosSantiagoContext context)
        {
            _context = context;
        }

        // GET: api/Comentario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetComentarios()
        {
            return await _context.Comentarios.ToListAsync();
        }

        // GET: api/Comentario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Comentario>> GetComentario(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);

            if (comentario == null)
                return NotFound();

            return comentario;
        }

        // 🔗 GET: api/Comentario/PorPerfil/3
        [HttpGet("PorPerfil/{perfilId}")]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetComentariosPorPerfil(int perfilId)
        {
            var comentarios = await _context.Comentarios
                .Where(c => c.CarlosSantiagoId == perfilId) // 🔄 CAMBIO AQUÍ
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();

            return Ok(comentarios);
        }

        // POST: api/Comentario
        [HttpPost]
        public async Task<ActionResult<Comentario>> PostComentario(Comentario comentario)
        {
            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetComentario), new { id = comentario.Id }, comentario);
        }

        // DELETE: api/Comentario/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComentario(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null)
                return NotFound();

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
