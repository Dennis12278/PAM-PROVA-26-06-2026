using System.Text.Json;
using Prova.Models;

namespace Prova.Services
{
    public class BrasilApiService
    {
        HttpClient client;
        Endereco endereco;
        JsonSerializerOptions options;

        public BrasilApiService()
        {
            client = new HttpClient();

            options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        public async Task<Endereco> BuscarCep(string cep)
        {
            string url = $"brasilapi.com/api/cep/v1/02110010";

            HttpResponseMessage response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var jsonresponse = await response.Content.ReadAsStringAsync();

                endereco = JsonSerializer.Deserialize<Endereco>(jsonresponse, options);

                return endereco;
            }

            return endereco;
        }
    }
}