using Loan.Shared.DTOs;
using Loan.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Loan.Web.Controllers
{
    public class ClientsController : Controller
    {
        private readonly HttpClient _http;

        public ClientsController(IHttpClientFactory clientFactory)
        {
            _http = clientFactory.CreateClient("LoanAPI");
        }

     
        public async Task<IActionResult> Index()
        {
            var clients = await _http.GetFromJsonAsync<List<ClientViewModel>>("api/clients");
            return View(clients);
        }

    
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

    
        [HttpPost]
        public async Task<IActionResult> Create(ClientCreateViewModel client)
        {
            if (!ModelState.IsValid)
                return View(client);

            var response = await _http.PostAsJsonAsync("api/clients", client);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "შეცდომა კლიენტის დამატებისას");
            return View(client);
        }

    
        public async Task<IActionResult> Details(int id)
        {
            var client = await _http.GetFromJsonAsync<ClientViewModel>($"api/clients/{id}");
            if (client == null) return NotFound();
            return View(client);
        }

      
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _http.DeleteAsync($"api/clients/{id}");
            return RedirectToAction("Index");
        }
    }
}
