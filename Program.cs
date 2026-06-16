using Exo.WebApi.Contexts;
using Exo.WebApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ExoContext>();
builder.Services.AddTransient<ProjetoRepository>();
builder.Services.AddControllers();
builder.Services.AddTransient<UsuarioRepository>();

var app = builder.Build();

app.MapControllers();

app.Run();
