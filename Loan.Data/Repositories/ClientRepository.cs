using Dapper;
using Loan.Data.Interfaces;
using Loan.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loan.Data.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly IDbConnection _db;
        public ClientRepository(IDbConnection db) => _db = db;

        public async Task<int> AddClientAsync(ClientCreateDTO client)
        {
            var sql = @"INSERT INTO Clients (FirstName, LastName, PersonalNumber, MonthlyIncome)
                    VALUES (@FirstName, @LastName, @PersonalNumber, @MonthlyIncome);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await _db.QuerySingleAsync<int>(sql, client);
        }

        public async Task<IEnumerable<ClientDTO>> GetAllClientsAsync()
        {
            var sql = "SELECT * FROM Clients";
            return await _db.QueryAsync<ClientDTO>(sql);
        }

        public async Task<ClientDTO?> GetClientByIdAsync(int id)
        {
            var sql = "SELECT * FROM Clients WHERE Id = @Id";
            return await _db.QuerySingleOrDefaultAsync<ClientDTO>(sql, new { Id = id });
        }

        public async Task UpdateClientAsync(int id, ClientUpdateDTO client)
        {
            var sql = @"UPDATE Clients SET FirstName=@FirstName, LastName=@LastName, MonthlyIncome=@MonthlyIncome
                    WHERE Id=@Id";
            await _db.ExecuteAsync(sql, new { client.FirstName, client.LastName, client.MonthlyIncome, Id = id });
        }

        public async Task DeleteClientAsync(int id)
        {
            var sql = "DELETE FROM Clients WHERE Id=@Id";
            await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
