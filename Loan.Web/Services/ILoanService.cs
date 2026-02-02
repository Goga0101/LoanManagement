using Loan.Web.Models;

namespace Loan.Web.Services
{
    public interface ILoanService
    {
        Task<List<LoanApplicationViewModel>> GetAllAsync();
        Task<LoanApplicationViewModel?> GetByIdAsync(int id);
        Task<bool> CreateAsync(LoanCreateViewModel model);
        Task ApproveAsync(int id);
        Task RejectAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
