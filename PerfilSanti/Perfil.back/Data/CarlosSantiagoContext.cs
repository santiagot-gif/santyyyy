using Microsoft.EntityFrameworkCore;

namespace Perfil.back.Data
{
    public class CarlosSantiagoContext : DbContext
    {
        public CarlosSantiagoContext(DbContextOptions<CarlosSantiagoContext> options) : base(options)
        {
        }

        public DbSet<Models.CarlosSantiago> CarlosSantiagos { get; set; }
        public DbSet<Models.Comentario> Comentarios { get; set; }
    }
}
