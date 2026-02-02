using Loan.API.Services;
using Loan.Shared.DTOs;
using Loan.Shared.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Loan.API.Controllers
{
    [ApiController]
    [Route("api/loans")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoansController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        // Register loan
        [HttpPost]
        public async Task<IActionResult> RegisterLoan([FromBody] LoanApplicationCreateDTO loan)
        {
            var id = await _loanService.RegisterLoanApplicationAsync(loan);
            return Ok(new { LoanId = id });
        }

        // Approve loan
        [HttpPost("{loanId}/approve")]
        public async Task<IActionResult> ApproveLoan(int loanId)
        {
            await _loanService.ApproveLoanAsync(loanId);
            return Ok();
        }


        [HttpPost("{loanId}/reject")]
        public async Task<IActionResult> RejectLoan(int loanId)
        {
            await _loanService.RejectLoanAsync(loanId);
            return Ok();
        }

        // Get loan by Id (Loan + Client + RepaymentSchedules)
        [HttpGet("{loanId}")]
        public async Task<IActionResult> GetLoan(int loanId)
        {
            var loan = await _loanService.GetLoanByIdAsync(loanId);
            if (loan == null) return NotFound();
            return Ok(loan);
        }

        // Get all loans (optional filtering via query params)
        [HttpGet]
        public async Task<IActionResult> GetAllLoans([FromQuery] int? clientId = null, [FromQuery] LoanStatus? status = null)
        {
            var loans = await _loanService.GetAllLoansAsync(clientId, status);
            return Ok(loans);
        }

        // Get repayment schedules only
        [HttpGet("{loanId}/repayments")]
        public async Task<IActionResult> GetRepayments(int loanId)
        {
            var schedules = await _loanService.GetRepaymentSchedulesAsync(loanId);
            return Ok(schedules);
        }

        // Delete loan
        [HttpDelete("{loanId}")]
        public async Task<IActionResult> DeleteLoan(int loanId)
        {
            await _loanService.DeleteLoanAsync(loanId);
            return NoContent();
        }
    }
}
