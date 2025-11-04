using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using AdManagementMVC.Models;
using AdManagementMVC.DTOs;

namespace AdManagementMVC.Services
{
    public class SubscriberService
    {
        private readonly HttpClient _httpClient;

        public SubscriberService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AdCreationViewModel> GetSubscriberAsync(string subscriptionNumber)
        {
            var url = $"https://localhost:7195/api/subscribers/{subscriptionNumber}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var subscriber = await response.Content.ReadFromJsonAsync<AdCreationViewModel>();
            return subscriber;
        }

        public async Task<bool> UpdateSubscriberAsync(string subscriptionNumber, SubscriberDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"https://localhost:7195/api/subscribers/{subscriptionNumber}", dto);
            var content = await response.Content.ReadAsStringAsync();

            return response.IsSuccessStatusCode;
        }

    }
}
