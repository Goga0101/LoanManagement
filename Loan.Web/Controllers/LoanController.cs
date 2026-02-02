using Loan.Shared.DTOs;
using Loan.Web.Models;
using Loan.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Loan.Web.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        public async Task<IActionResult> Index()
        {
            var loans = await _loanService.GetAllAsync();
            return View(loans);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoanCreateViewModel loan)
        {
            if (!ModelState.IsValid)
                return View(loan);

            var success = await _loanService.CreateAsync(loan);

            if (success)
            {
                TempData["Success"] = "სესხის განაცხადი წარმატებით გაიგზავნა";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "სესხის გაგზავნა ვერ მოხერხდა");
            return View(loan);
        }

        public async Task<IActionResult> Details(int id)
        {
            var loan = await _loanService.GetByIdAsync(id);
            if (loan == null)
                return NotFound();

            return View(loan);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            await _loanService.ApproveAsync(id);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            await _loanService.RejectAsync(id);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _loanService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
