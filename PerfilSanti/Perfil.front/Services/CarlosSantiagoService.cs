using System.Net.Http.Json;
using System.Net.Http.Headers;
using Perfil.front.Models;

namespace Perfil.front.Services
{
    public class CarlosSantiagoService
    {
        private readonly HttpClient _http;

        public CarlosSantiagoService(HttpClient http)
        {
            _http = http;
        }

        // 🔹 Obtener todos los perfiles
        public async Task<List<CarlosSantiago>> GetPerfilesAsync()
        {
            var result = await _http.GetFromJsonAsync<List<CarlosSantiago>>("api/CarlosSantiago");
            return result ?? new List<CarlosSantiago>();
        }

        // 🔹 Obtener un perfil por ID
        public async Task<CarlosSantiago?> GetPerfilAsync(int id)
        {
            return await _http.GetFromJsonAsync<CarlosSantiago>($"api/CarlosSantiago/{id}");
        }

        // 🔹 Crear un nuevo perfil con imagen física
        public async Task<CarlosSantiago?> CrearPerfilAsync(CarlosSantiago perfil, Stream? imagenStream = null, string? nombreArchivo = null)
        {
            using var content = new MultipartFormDataContent();

            // Campos de texto
            content.Add(new StringContent(perfil.Nombre ?? ""), "Nombre");
            content.Add(new StringContent(perfil.Email ?? ""), "Email");
            content.Add(new StringContent(perfil.Telefono ?? ""), "Telefono");
            content.Add(new StringContent(perfil.Direccion ?? ""), "Direccion");

            // Archivo (si hay)
            if (imagenStream != null && !string.IsNullOrEmpty(nombreArchivo))
            {
                var fileContent = new StreamContent(imagenStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg"); // o image/png
                content.Add(fileContent, "Foto", nombreArchivo);
            }

            var response = await _http.PostAsync("api/CarlosSantiago", content);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<CarlosSantiago>();
        }

        // 🔹 Eliminar un perfil
        public async Task<bool> DeletePerfilAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/CarlosSantiago/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
