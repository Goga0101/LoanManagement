using Loan.Shared.DTOs;
using Loan.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Loan.Web.Controllers
{
    public class LoanController : Controller
    {
        private readonly HttpClient _http;

        public LoanController(IHttpClientFactory clientFactory)
        {
            _http = clientFactory.CreateClient("LoanAPI");
        }

   
        public async Task<IActionResult> Index()
        {
            var loans = await _http.GetFromJsonAsync<List<LoanApplicationViewModel>>("api/loans");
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

            var response = await _http.PostAsJsonAsync("api/loans", loan);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "სესხის განაცხადი წარმატებით გაიგზავნა";
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API შეცდომა: {error}");

            return View(loan);
        }

     
        public async Task<IActionResult> Details(int id)
        {
            var loan = await _http.GetFromJsonAsync<LoanApplicationViewModel>($"api/loans/{id}");
            if (loan == null) return NotFound();
            return View(loan);
        }

     
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var response = await _http.PostAsync($"api/loans/{id}/approve", null);
            return RedirectToAction("Details", new { id });
        }


     
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            await _http.PostAsync($"api/loans/{id}/reject", null);
            return RedirectToAction("Details", new { id });
        }

    
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _http.DeleteAsync($"api/loans/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            TempData["Error"] = "Failed to delete loan.";
            return RedirectToAction("Index");
        }
    }
}
