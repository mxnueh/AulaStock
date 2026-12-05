using System.Net;
using System.Net.Http.Json;
using CalculadoraWF.Entities;

namespace CalculadoraWF.Services
{
    /// <summary>
    /// Cliente HTTP de la API: la interfaz nunca accede a la base de datos directamente.
    /// </summary>
    public class MaterialApiClient
    {
        public const string BaseAddress = "http://localhost:5080/";

        private static readonly HttpClient Http = new() { BaseAddress = new Uri(BaseAddress) };

        public async Task<List<Material>> GetAllAsync() =>
            await Http.GetFromJsonAsync<List<Material>>("api/materials") ?? new List<Material>();

        /// <summary>Crea el material. Devuelve los errores de validación (vacío si se guardó).</summary>
        public async Task<List<string>> CreateAsync(Material material)
        {
            using var response = await Http.PostAsJsonAsync("api/materials", material);
            return await ReadErrorsAsync(response);
        }

        /// <summary>Actualiza el material. Devuelve los errores de validación (vacío si se guardó).</summary>
        public async Task<List<string>> UpdateAsync(Material material)
        {
            using var response = await Http.PutAsJsonAsync($"api/materials/{material.Id}", material);
            return await ReadErrorsAsync(response);
        }

        public async Task DeleteAsync(int id)
        {
            using var response = await Http.DeleteAsync($"api/materials/{id}");
            if (response.StatusCode != HttpStatusCode.NotFound)
            {
                response.EnsureSuccessStatusCode();
            }
        }

        private static async Task<List<string>> ReadErrorsAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return new List<string>();
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                try
                {
                    return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
                }
                catch (System.Text.Json.JsonException)
                {
                    return new List<string> { "Los datos enviados no son válidos." };
                }
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new List<string> { "El material ya no existe." };
            }

            response.EnsureSuccessStatusCode();
            return new List<string>();
        }
    }
}
