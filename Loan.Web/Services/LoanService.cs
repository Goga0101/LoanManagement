using Loan.Web.Models;

namespace Loan.Web.Services
{
    public class LoanService : ILoanService
    {
        private readonly HttpClient _http;

        public LoanService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("LoanAPI");
        }

        public async Task<List<LoanApplicationViewModel>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<LoanApplicationViewModel>>("api/loans")
                   ?? new List<LoanApplicationViewModel>();
        }

        public async Task<LoanApplicationViewModel?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<LoanApplicationViewModel>($"api/loans/{id}");
        }

        public async Task<bool> CreateAsync(LoanCreateViewModel model)
        {
            var response = await _http.PostAsJsonAsync("api/loans", model);
            return response.IsSuccessStatusCode;
        }

        public async Task ApproveAsync(int id)
        {
            await _http.PostAsync($"api/loans/{id}/approve", null);
        }

        public async Task RejectAsync(int id)
        {
            await _http.PostAsync($"api/loans/{id}/reject", null);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/loans/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
