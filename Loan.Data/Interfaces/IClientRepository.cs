using Loan.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loan.Data.Interfaces
{
    public interface IClientRepository
    {
        Task<int> AddClientAsync(ClientCreateDTO client);
        Task<IEnumerable<ClientDTO>> GetAllClientsAsync();
        Task<ClientDTO?> GetClientByIdAsync(int id);
        Task UpdateClientAsync(int id, ClientUpdateDTO client);
        Task DeleteClientAsync(int id);
    }
}
