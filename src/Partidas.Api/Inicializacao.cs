using Microsoft.EntityFrameworkCore;
using Partidas.Api.Http;
using Partidas.Api.Persistencia;
using Partidas.Api.TempoReal;

var builder = WebApplication.CreateBuilder(args);
var conexao = builder.Configuration.GetConnectionString("Partidas")
    ?? throw new InvalidOperationException("Configure a conexão ConnectionStrings:Partidas.");

builder.Services.AddDbContext<PartidasContexto>(options => options.UseSqlServer(conexao));

builder.Services.AddSignalR();
builder.Services.AddSingleton<NotificadorDeSalas>();

var api = builder.Build();
api.UseDefaultFiles();
api.UseStaticFiles();
api.MapearSalas();
api.MapHub<PartidasHub>("/hubs/partidas");
api.Run();
