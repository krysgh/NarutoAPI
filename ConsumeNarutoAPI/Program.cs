using ConsumeNarutoAPI.Services;
using ConsumeNarutoAPI.Services.Interfaces;
using NarutoAPI.Repositories;
using NarutoAPI.Repositories.Interfaces;
using NarutoAPI.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<DbConnection>();
builder.Services.AddScoped<INarutoRepository, NarutoRepository>();


builder.Services.AddHttpClient<IConsumeNarutoAPIService, ConsumeNarutoAPIService>(client =>
{
    client.BaseAddress = new Uri("https://dattebayo-api.onrender.com/");
});


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
