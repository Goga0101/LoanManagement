using Loan.Data.Interfaces;
using Loan.Shared.DTOs;

namespace Loan.API.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repo;
        public ClientService(IClientRepository repo) => _repo = repo;

        public async Task<int> CreateClientAsync(ClientCreateDTO client)
        {
            if (string.IsNullOrWhiteSpace(client.PersonalNumber))
                throw new ArgumentException("Personal number is required");
            return await _repo.AddClientAsync(client);
        }

        public async Task<IEnumerable<ClientDTO>> GetAllClientsAsync()
            => await _repo.GetAllClientsAsync();

        public async Task<ClientDTO?> GetClientByIdAsync(int id)
            => await _repo.GetClientByIdAsync(id);

        public async Task UpdateClientAsync(int id, ClientUpdateDTO client)
            => await _repo.UpdateClientAsync(id, client);

        public async Task DeleteClientAsync(int id)
            => await _repo.DeleteClientAsync(id);
    }
}
