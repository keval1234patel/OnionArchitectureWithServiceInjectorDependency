using Microsoft.EntityFrameworkCore;
using Onion.Domain.Data;
using Onion.Repository.IRepository;
using Onion.Repository.Repository;
using Onion.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var ConnectionString = "Server=DESKTOP-M21CQV2;Database=New_StudentDb_Onion;Trusted_Connection=True;TrustServerCertificate=True"; //builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(ConnectionString));

// 2. Repositories
// These must be registered so the UnitOfWork can resolve them via IServiceProvider
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// 3. Unit of Work
// Injecting IServiceProvider is handled automatically by .NET
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 4. Services
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student API V1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
