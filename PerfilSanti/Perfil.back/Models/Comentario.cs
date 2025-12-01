using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Perfil.back.Models
{
    public class Comentario
    {
        [Key]
        public int Id { get; set; }

        public string Texto { get; set; } = string.Empty;

        // FK hacia CarlosSantiago
        public int CarlosSantiagoId { get; set; }

        // Fecha del comentario — añade esta propiedad para evitar el error
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        // Navegación inversa (ignorada por JSON para evitar ciclos)
        [JsonIgnore]
        public CarlosSantiago? CarlosSantiago { get; set; }
    }
}
