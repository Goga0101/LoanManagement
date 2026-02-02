using Loan.Data.Interfaces;
using Loan.Shared.DTOs;
using Loan.Shared.Enums;
using System.Data;

namespace Loan.API.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanApplicationRepository _loanRepo;
        private readonly IClientRepository _clientRepo;
        private readonly IDbConnection _db;

        public LoanService(ILoanApplicationRepository loanRepo, IClientRepository clientRepo, IDbConnection db)
        {
            _loanRepo = loanRepo;
            _clientRepo = clientRepo;
            _db = db;
        }

        public async Task<int> RegisterLoanApplicationAsync(LoanApplicationCreateDTO loan)
        {
            var client = await _clientRepo.GetClientByIdAsync(loan.ClientId);
            if (client == null) throw new KeyNotFoundException("Client not found");

            var monthlyPayment = loan.Amount / loan.TermInMonths;
            var status = monthlyPayment > client.MonthlyIncome * 0.45m ? LoanStatus.Rejected : LoanStatus.Pending;

            var loanDto = new LoanApplicationDTO
            {
                ClientId = loan.ClientId,
                Amount = loan.Amount,
                TermInMonths = loan.TermInMonths,
                Status = status,
                CreatedAt = DateTime.UtcNow
            };

            return await _loanRepo.AddLoanApplicationAsync(loanDto);
        }

        public async Task ApproveLoanAsync(int loanId)
        {
            if (_db.State != ConnectionState.Open) _db.Open();
            using var transaction = _db.BeginTransaction();

            var loan = await _loanRepo.GetLoanApplicationByIdAsync(loanId, transaction);
            if (loan == null) throw new KeyNotFoundException("Loan not found");

            await _loanRepo.UpdateLoanStatusAsync(loanId, LoanStatus.Approved, transaction);

            var monthlyPayment = loan.Amount / loan.TermInMonths;
            var schedules = Enumerable.Range(1, loan.TermInMonths)
                .Select(i => new RepaymentScheduleDTO
                {
                    LoanId = loanId,
                    DueDate = DateTime.UtcNow.AddMonths(i),
                    AmountToPay = monthlyPayment
                }).ToList();

            await _loanRepo.AddRepaymentSchedulesAsync(schedules, transaction);

            transaction.Commit();
            _db.Close();
        }


        public async Task RejectLoanAsync(int loanId)
        {
            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();

            var loan = await _loanRepo.GetLoanApplicationByIdAsync(loanId, transaction);
            if (loan == null)
                throw new KeyNotFoundException("Loan not found");

            await _loanRepo.UpdateLoanStatusAsync(loanId, LoanStatus.Rejected, transaction);

            transaction.Commit();
            _db.Close();
        }



        public async Task<IEnumerable<LoanApplicationDTO>> GetAllLoansAsync(int? clientId = null, LoanStatus? status = null)
            => await _loanRepo.GetAllLoanApplicationsAsync(clientId, status);

        public async Task<LoanApplicationDTO?> GetLoanByIdAsync(int loanId)
        {
            var loan = await _loanRepo.GetLoanApplicationByIdAsync(loanId);
            if (loan == null) return null;

            var schedules = await _loanRepo.GetRepaymentSchedulesByLoanIdAsync(loanId);
            loan.Repayments = schedules;
            return loan;
        }

        public async Task<IEnumerable<RepaymentScheduleDTO>> GetRepaymentSchedulesAsync(int loanId)
            => await _loanRepo.GetRepaymentSchedulesByLoanIdAsync(loanId);

        public async Task DeleteLoanAsync(int loanId)
            => await _loanRepo.DeleteLoanAsync(loanId);
    }
}
