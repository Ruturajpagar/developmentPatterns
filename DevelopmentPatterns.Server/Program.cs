using DevelopmentPatterns.Server.UnitOfWork.Interface;
using DevelopmentPatterns.Server.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using DevelopmentPatterns.Server.Repositories.Interfaces;
using DevelopmentPatterns.Server.Repositories;
using DevelopmentPatterns.Server.Data;

var builder = WebApplication.CreateBuilder(args);

var dbConnectionString = builder.Configuration.GetConnectionString("DbConnectionString") 
    ?? throw new InvalidOperationException("Connection string 'dbConnectionString' not found.");

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(dbConnectionString));

// Register repositories and Unit of Work with Scoped lifetime
builder.Services.AddScoped<INamesRepository, NamesRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
