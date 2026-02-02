using Loan.API.Infrastructure;
using Loan.API.Services;
using Loan.Data.Interfaces;
using Loan.Data.Repositories;
using System.Data;
using System.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<IDbConnection>(sp =>
{
    var conn = new SqlConnection(connectionString);
    conn.Open();
    return conn;
});

//// Register IDbConnection
//builder.Services.AddScoped<IDbConnection>(sp => new SqlConnection(connectionString));

//// Repositories
//builder.Services.AddScoped<IClientRepository, ClientRepository>();
//builder.Services.AddScoped<ILoanApplicationRepository, LoanApplicationRepository>();

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();

builder.Services.AddScoped<ILoanApplicationRepository, LoanApplicationRepository>();
builder.Services.AddScoped<ILoanService, LoanService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


//  ????? ????????????? ???? ???????
using (var scope = app.Services.CreateScope())
{
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var connStr = config.GetConnectionString("DefaultConnection");

    DatabaseInitializer.Initialize(connStr);
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
