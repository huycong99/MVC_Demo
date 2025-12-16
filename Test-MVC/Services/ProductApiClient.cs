using System.Text.Json;
using Test_MVC.ViewModel;

namespace Test_MVC.Services
{
    
        public class ProductApiClient
        {
            private readonly HttpClient _httpClient;

            public ProductApiClient(HttpClient httpClient)
            {
                _httpClient = httpClient;
            }

            public async Task<List<ProductViewModel>> GetAllAsync()
            {
                var response = await _httpClient.GetAsync("api/products");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<ProductViewModel>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
            }

            public async Task<ProductViewModel?> GetByIdAsync(int id)
            {
                var response = await _httpClient.GetAsync($"api/products/{id}");

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ProductViewModel>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
        }
    }

