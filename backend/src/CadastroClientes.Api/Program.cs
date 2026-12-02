using CadastroClientes.Application;
using CadastroClientes.Infrastructure;
using CadastroClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

const string PoliticaCors = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.ContentRootPath);

var origensPermitidas = builder.Configuration.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy(PoliticaCors, p => p
    .WithOrigins(origensPermitidas)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// O banco versionado já contém as tabelas. EnsureCreated é só uma rede de segurança:
// não altera um banco existente e só cria o arquivo se ele tiver sido apagado.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    app.Logger.LogInformation("Banco SQLite em uso: {Caminho}", db.Database.GetDbConnection().DataSource);
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // documento em /openapi/v1.json
}

app.UseCors(PoliticaCors);
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/api/clientes")).ExcludeFromDescription();

app.Run();

public partial class Program { }
