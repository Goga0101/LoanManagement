using Dapper;
using System.Data.SqlClient;

namespace Loan.API.Infrastructure
{
    public static class DatabaseInitializer
    {
        public static void Initialize(string connectionString)
        {
            
            var masterConnection =
                connectionString.Replace("Database=LoanManagement", "Database=master");

            using (var conn = new SqlConnection(masterConnection))
            {
                conn.Open();

                
                conn.Execute(@"
                IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LoanManagement')
                BEGIN
                    CREATE DATABASE LoanManagement;
                END
            ");
            }

         
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

             
                conn.Execute(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clients' AND xtype='U')
                CREATE TABLE Clients (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    FirstName NVARCHAR(100) NOT NULL,
                    LastName NVARCHAR(100) NOT NULL,
                    PersonalNumber NVARCHAR(50) NOT NULL UNIQUE,
                    MonthlyIncome DECIMAL(18,2) NOT NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                );
            ");

             
                conn.Execute(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LoanApplications' AND xtype='U')
                CREATE TABLE LoanApplications (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ClientId INT NOT NULL,
                    Amount DECIMAL(18,2) NOT NULL,
                    TermInMonths INT NOT NULL,
                    Status INT NOT NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    CONSTRAINT FK_LoanApplications_Clients
                        FOREIGN KEY (ClientId) REFERENCES Clients(Id)
                        ON DELETE CASCADE
                );
            ");

             
                conn.Execute(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RepaymentSchedules' AND xtype='U')
                CREATE TABLE RepaymentSchedules (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    LoanId INT NOT NULL,
                    DueDate DATETIME NOT NULL,
                    AmountToPay DECIMAL(18,2) NOT NULL,
                    CONSTRAINT FK_RepaymentSchedules_LoanApplications
                        FOREIGN KEY (LoanId) REFERENCES LoanApplications(Id)
                        ON DELETE CASCADE
                );
            ");
            }
        }
    }
}
