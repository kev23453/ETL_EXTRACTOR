using Application.Interfaces;

namespace Infrastructure.Extractors
{
    public class ApiExtractor : IExtractor
    {
        private readonly HttpClient _http;

        public ApiExtractor(HttpClient http)
        {
            _http = http;
        }

        public async Task ExtractAsync()
        {
            var response = await _http.GetAsync("https://jsonplaceholder.typicode.com/posts");
            var data = await response.Content.ReadAsStringAsync();

            Console.WriteLine("API: datos obtenidos");

            await File.WriteAllTextAsync("staging_api.json", data);
        }
    }
}