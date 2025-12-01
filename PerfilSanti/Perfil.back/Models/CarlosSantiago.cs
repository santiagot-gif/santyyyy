using System.ComponentModel.DataAnnotations;
namespace Perfil.back.Models
{
    public class CarlosSantiago
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Foto { get; set; } = string.Empty;
        public List<Comentario> Comentarios { get; set; } = new();
    }
}
