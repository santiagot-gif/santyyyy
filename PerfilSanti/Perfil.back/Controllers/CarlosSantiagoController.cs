using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Perfil.back.Data;
using Perfil.back.Models;

namespace Perfil.Back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarlosSantiagoController : ControllerBase
    {
        private readonly CarlosSantiagoContext _context;
        private readonly IWebHostEnvironment _env;

        public CarlosSantiagoController(CarlosSantiagoContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ OBTENER TODOS LOS PERFILES (con Comentarios incluidos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarlosSantiago>>> GetPerfiles()
        {
            try
            {
                var perfiles = await _context.CarlosSantiagos
                    .AsNoTracking()
                    .Include(p => p.Comentarios)
                    .ToListAsync();

                return Ok(perfiles);
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    return Problem(detail: ex.ToString(), title: "Error al obtener perfiles");
                return Problem(title: "Error al obtener perfiles");
            }
        }

        // ✅ OBTENER UN PERFIL POR ID
        [HttpGet("{id}")]
        public async Task<ActionResult<CarlosSantiago>> GetPerfil(int id)
        {
            try
            {
                var perfil = await _context.CarlosSantiagos
                    .AsNoTracking()
                    .Include(p => p.Comentarios)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (perfil == null)
                    return NotFound();

                return Ok(perfil);
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    return Problem(detail: ex.ToString(), title: "Error al obtener perfil");
                return Problem(title: "Error al obtener perfil");
            }
        }

        // ✅ CREAR PERFIL Y GUARDAR IMAGEN EN wwwroot/Images
        [HttpPost]
        [RequestSizeLimit(10_000_000)] // Límite 10 MB
        public async Task<ActionResult<CarlosSantiago>> PostPerfil([FromForm] CarlosSantiagoDto dto)
        {
            try
            {
                var perfil = new CarlosSantiago
                {
                    Nombre = dto.Nombre ?? string.Empty,
                    Email = dto.Email ?? string.Empty,
                    Telefono = dto.Telefono ?? string.Empty,
                    Direccion = dto.Direccion ?? string.Empty
                };

                // 📁 Crear carpeta si no existe
                var imagesFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "Images");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                // 📸 Guardar archivo
                if (dto.Foto != null && dto.Foto.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Foto.FileName)}";
                    var filePath = Path.Combine(imagesFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.Foto.CopyToAsync(stream);
                    }

                    // Guardar la ruta relativa (para usarla en el frontend)
                    perfil.Foto = $"Images/{fileName}";
                }

                _context.CarlosSantiagos.Add(perfil);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetPerfil), new { id = perfil.Id }, perfil);
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    return Problem(detail: ex.ToString(), title: "Error al crear perfil");
                return Problem(title: "Error al crear perfil");
            }
        }

        // ✅ ACTUALIZAR PERFIL
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPerfil(int id, CarlosSantiago perfil)
        {
            if (id != perfil.Id)
                return BadRequest();

            try
            {
                _context.Entry(perfil).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PerfilExists(id))
                    return NotFound();
                throw;
            }
        }

        // ✅ ELIMINAR PERFIL
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerfil(int id)
        {
            var perfil = await _context.CarlosSantiagos.FindAsync(id);
            if (perfil == null)
                return NotFound();

            _context.CarlosSantiagos.Remove(perfil);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool PerfilExists(int id) =>
            _context.CarlosSantiagos.Any(e => e.Id == id);
    }

    // DTO para recibir el formulario con archivo
    public class CarlosSantiagoDto
    {
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public IFormFile? Foto { get; set; }
    }
}
