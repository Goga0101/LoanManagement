using Dapper;
using Loan.Data.Interfaces;
using Loan.Shared.DTOs;
using Loan.Shared.Enums;
using System.Data;

namespace Loan.Data.Repositories
{
    public class LoanApplicationRepository : ILoanApplicationRepository
    {
        private readonly IDbConnection _db;
        public LoanApplicationRepository(IDbConnection db) => _db = db;

        public async Task<int> AddLoanApplicationAsync(LoanApplicationDTO loan, IDbTransaction? transaction = null)
        {
            var sql = @"INSERT INTO LoanApplications (ClientId, Amount, TermInMonths, Status, CreatedAt)
                    VALUES (@ClientId, @Amount, @TermInMonths, @Status, @CreatedAt);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await _db.QuerySingleAsync<int>(new CommandDefinition(sql, loan, transaction: transaction));
        }

        public async Task<LoanApplicationDTO?> GetLoanApplicationByIdAsync(int loanId, IDbTransaction? transaction = null)
        {
            var sql = @"SELECT la.*, c.Id, c.FirstName, c.LastName, c.PersonalNumber, c.MonthlyIncome
                    FROM LoanApplications la
                    INNER JOIN Clients c ON la.ClientId = c.Id
                    WHERE la.Id = @Id";

            var lookup = new Dictionary<int, LoanApplicationDTO>();
            var result = await _db.QueryAsync<LoanApplicationDTO, ClientDTO, LoanApplicationDTO>(
                new CommandDefinition(sql, new { Id = loanId }, transaction: transaction),
                (loan, client) =>
                {
                    if (!lookup.TryGetValue(loan.Id, out var l))
                    {
                        l = loan;
                        lookup.Add(l.Id, l);
                    }
                    l.Client = client;
                    return l;
                }, splitOn: "Id"
            );
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<LoanApplicationDTO>> GetAllLoanApplicationsAsync(int? clientId = null, LoanStatus? status = null)
        {
            var sql = @"SELECT la.*, c.Id, c.FirstName, c.LastName, c.PersonalNumber, c.MonthlyIncome
                    FROM LoanApplications la
                    INNER JOIN Clients c ON la.ClientId = c.Id
                    WHERE (@ClientId IS NULL OR la.ClientId=@ClientId)
                    AND (@Status IS NULL OR la.Status=@Status)";

            var lookup = new Dictionary<int, LoanApplicationDTO>();
            var result = await _db.QueryAsync<LoanApplicationDTO, ClientDTO, LoanApplicationDTO>(
                sql,
                (loan, client) =>
                {
                    if (!lookup.TryGetValue(loan.Id, out var l))
                    {
                        l = loan;
                        lookup.Add(l.Id, l);
                    }
                    l.Client = client;
                    return l;
                },
                new { ClientId = clientId, Status = status },
                splitOn: "Id"
            );
            return result;
        }

        public async Task UpdateLoanStatusAsync(int loanId, LoanStatus status, IDbTransaction? transaction = null)
        {
            var sql = "UPDATE LoanApplications SET Status=@Status WHERE Id=@Id";
            await _db.ExecuteAsync(new CommandDefinition(sql, new { Status = status, Id = loanId }, transaction: transaction));
        }

        public async Task AddRepaymentSchedulesAsync(IEnumerable<RepaymentScheduleDTO> schedules, IDbTransaction? transaction = null)
        {
            var sql = @"INSERT INTO RepaymentSchedules (LoanId, DueDate, AmountToPay)
                    VALUES (@LoanId, @DueDate, @AmountToPay)";
            await _db.ExecuteAsync(new CommandDefinition(sql, schedules, transaction: transaction));
        }

        public async Task<IEnumerable<RepaymentScheduleDTO>> GetRepaymentSchedulesByLoanIdAsync(int loanId)
        {
            var sql = "SELECT * FROM RepaymentSchedules WHERE LoanId=@LoanId ORDER BY DueDate";
            return await _db.QueryAsync<RepaymentScheduleDTO>(sql, new { LoanId = loanId });
        }

        public async Task DeleteLoanAsync(int loanId)
        {
            var sqlSchedules = "DELETE FROM RepaymentSchedules WHERE LoanId=@LoanId";
            await _db.ExecuteAsync(sqlSchedules, new { LoanId = loanId });

            var sqlLoan = "DELETE FROM LoanApplications WHERE Id=@Id";
            await _db.ExecuteAsync(sqlLoan, new { Id = loanId });
        }
    }
}
