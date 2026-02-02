using Loan.Shared.DTOs;
using Loan.Web.Models;
using Loan.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Loan.Web.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _clientService.GetAllAsync();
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

            var success = await _clientService.CreateAsync(client);

            if (success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "შეცდომა კლიენტის დამატებისას");
            return View(client);
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = await _clientService.GetByIdAsync(id);
            if (client == null)
                return NotFound();

            return View(client);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _clientService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
