namespace Perfil.front.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int CarlosSantiagoId { get; set; }
    }
}
