using System.Net.Http;
using System.Threading.Tasks;

namespace GiftOfGivers.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetApiDataAsync(string endpoint)
        {
            var response = await _httpClient.GetAsync("https://localhost:5001/api/" + endpoint);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
