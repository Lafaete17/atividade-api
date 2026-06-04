using Exo.WebApi.Contexts;
using Exo.WebApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ExoContext>();
builder.Services.AddTransient<ProjetoRepository>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
