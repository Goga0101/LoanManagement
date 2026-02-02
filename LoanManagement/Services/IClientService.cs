using Loan.Shared.DTOs;

namespace Loan.API.Services
{
    public interface IClientService
    {
        Task<int> CreateClientAsync(ClientCreateDTO client);
        Task<IEnumerable<ClientDTO>> GetAllClientsAsync();
        Task<ClientDTO?> GetClientByIdAsync(int id);
        Task UpdateClientAsync(int id, ClientUpdateDTO client);
        Task DeleteClientAsync(int id);
    }
}
