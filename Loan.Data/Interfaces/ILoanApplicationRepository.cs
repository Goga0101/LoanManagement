using Loan.Shared.DTOs;
using Loan.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loan.Data.Interfaces
{
    public interface ILoanApplicationRepository
    {
        Task<int> AddLoanApplicationAsync(LoanApplicationDTO loan, IDbTransaction? transaction = null);
        Task<LoanApplicationDTO?> GetLoanApplicationByIdAsync(int loanId, IDbTransaction? transaction = null);
        Task<IEnumerable<LoanApplicationDTO>> GetAllLoanApplicationsAsync(int? clientId = null, LoanStatus? status = null);
        Task UpdateLoanStatusAsync(int loanId, LoanStatus status, IDbTransaction? transaction = null);
        Task AddRepaymentSchedulesAsync(IEnumerable<RepaymentScheduleDTO> schedules, IDbTransaction? transaction = null);
        Task<IEnumerable<RepaymentScheduleDTO>> GetRepaymentSchedulesByLoanIdAsync(int loanId);
        Task DeleteLoanAsync(int loanId);
    }
}
