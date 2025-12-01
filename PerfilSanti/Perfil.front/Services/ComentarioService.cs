using System.Net.Http.Json;
using Perfil.front.Models;

namespace Perfil.front.Services
{
    public class ComentarioService
    {
        private readonly HttpClient _http;

        public ComentarioService(HttpClient http)
        {
            _http = http;
        }

        // Obtener todos los comentarios (no filtrados)
        public async Task<List<Comentario>> GetComentariosAsync()
        {
            var result = await _http.GetFromJsonAsync<List<Comentario>>("api/Comentario");
            return result ?? new List<Comentario>();
        }

        // Obtener comentario por ID
        public async Task<Comentario?> GetComentarioAsync(int id)
        {
            return await _http.GetFromJsonAsync<Comentario>($"api/Comentario/{id}");
        }

        // 🟢 Obtener comentarios de un perfil específico
        public async Task<List<Comentario>> GetComentariosPorPerfilAsync(int perfilId)
        {
            var result = await _http.GetFromJsonAsync<List<Comentario>>($"api/Comentario/PorPerfil/{perfilId}");
            return result ?? new List<Comentario>();
        }

        // 🟢 Crear comentario para un perfil
        public async Task<Comentario?> CrearComentarioParaPerfilAsync(int perfilId, string descripcion)
        {
            var nuevo = new Comentario
            {
                Descripcion = descripcion,
                Fecha = DateTime.Now,
                CarlosSantiagoId = perfilId
            };

            var response = await _http.PostAsJsonAsync("api/Comentario", nuevo);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<Comentario>();
        }

        // Eliminar comentario
        public async Task<bool> DeleteComentarioAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/Comentario/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
