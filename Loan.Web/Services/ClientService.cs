using Loan.Web.Models;

namespace Loan.Web.Services
{
    public class ClientService : IClientService
    {
        private readonly HttpClient _http;

        public ClientService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("LoanAPI");
        }

        public async Task<List<ClientViewModel>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<ClientViewModel>>("api/clients")
                   ?? new List<ClientViewModel>();
        }

        public async Task<ClientViewModel?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<ClientViewModel>($"api/clients/{id}");
        }

        public async Task<bool> CreateAsync(ClientCreateViewModel model)
        {
            var response = await _http.PostAsJsonAsync("api/clients", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/clients/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
