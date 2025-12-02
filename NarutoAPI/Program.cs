using ConsumeNarutoAPI.Services;
using ConsumeNarutoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Connections;
using NarutoAPI.Database;
using NarutoAPI.Repositories;
using NarutoAPI.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<DbConnection>();
builder.Services.AddScoped<INarutoRepository, NarutoRepository>();
builder.Services.AddScoped<IConsumeNarutoAPIService, ConsumeNarutoAPIService>();

builder.Services.AddHttpClient("NarutoAPI", client =>
{
    client.BaseAddress = new Uri("https://naruto-api.example.com/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
