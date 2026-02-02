using Loan.Web.Models;

namespace Loan.Web.Services
{
    public interface IClientService
    {
        Task<List<ClientViewModel>> GetAllAsync();
        Task<ClientViewModel?> GetByIdAsync(int id);
        Task<bool> CreateAsync(ClientCreateViewModel model);
        Task<bool> DeleteAsync(int id);
    }
}
