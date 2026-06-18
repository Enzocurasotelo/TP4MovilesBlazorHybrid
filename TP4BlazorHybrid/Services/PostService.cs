using System.Net.Http.Json;
using TP4BlazorHybrid.Models;

namespace TP4BlazorHybrid.Services
{
    // Servicio encargado de comunicarse con la API externa JSONPlaceholder.
    public class PostService
    {
        private readonly HttpClient _httpClient;

        // Recibimos HttpClient por inyección de dependencias.
        public PostService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET: obtiene todas las publicaciones desde el endpoint /posts.
        public async Task<List<Post>?> GetPostsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Post>>("posts");
        }

        // GET por ID: obtiene una publicación específica desde /posts/{id}.
        public async Task<Post?> GetPostByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Post>($"posts/{id}");
        }

        // POST: crea una nueva publicación enviando datos en formato JSON.
        public async Task<Post?> CreatePostAsync(Post post)
        {
            var response = await _httpClient.PostAsJsonAsync("posts", post);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Post>();
        }

        // PUT: actualiza una publicación existente usando su ID.
        public async Task<bool> UpdatePostAsync(Post post)
        {
            var response = await _httpClient.PutAsJsonAsync($"posts/{post.Id}", post);

            return response.IsSuccessStatusCode;
        }

        // DELETE: elimina una publicación usando su ID.
        public async Task<bool> DeletePostAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"posts/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}