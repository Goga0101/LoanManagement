using Loan.Shared.DTOs;
using Loan.Shared.Enums;

namespace Loan.API.Services
{
    public interface ILoanService
    {
        Task<int> RegisterLoanApplicationAsync(LoanApplicationCreateDTO loan);
        Task ApproveLoanAsync(int loanId);
        Task RejectLoanAsync(int loanId);

        Task<IEnumerable<LoanApplicationDTO>> GetAllLoansAsync(int? clientId = null, LoanStatus? status = null);
        Task<LoanApplicationDTO?> GetLoanByIdAsync(int loanId);
        Task<IEnumerable<RepaymentScheduleDTO>> GetRepaymentSchedulesAsync(int loanId);
        Task DeleteLoanAsync(int loanId);
    }
}