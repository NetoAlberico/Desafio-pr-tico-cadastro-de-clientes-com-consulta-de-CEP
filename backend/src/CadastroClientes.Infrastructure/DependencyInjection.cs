using CadastroClientes.Application.Abstractions;
using CadastroClientes.Infrastructure.Cep;
using CadastroClientes.Infrastructure.Data;
using CadastroClientes.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CadastroClientes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        var connectionString = ResolverConnectionString(
            configuration.GetConnectionString("Clientes") ?? "Data Source=Data/clientes.db",
            contentRootPath);

        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));
        services.AddScoped<IClienteRepository, ClienteRepository>();

        services.AddOptions<ViaCepOptions>()
            .Bind(configuration.GetSection(ViaCepOptions.Secao));

        // Cliente tipado: o IHttpClientFactory gerencia o ciclo de vida dos handlers.
        services.AddHttpClient<IProvedorCep, ViaCepProvedor>((sp, http) =>
        {
            var opcoes = sp.GetRequiredService<IOptions<ViaCepOptions>>().Value;
            http.BaseAddress = new Uri(opcoes.BaseUrl);
            http.Timeout = TimeSpan.FromSeconds(opcoes.TimeoutSegundos);
            http.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        });

        return services;
    }

    /// <summary>
    /// Caminhos relativos do arquivo SQLite são resolvidos a partir da pasta do projeto da API,
    /// para que o banco versionado seja usado independentemente de onde o comando foi executado.
    /// </summary>
    private static string ResolverConnectionString(string connectionString, string contentRootPath)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString);
        if (!string.IsNullOrEmpty(builder.DataSource) &&
            builder.DataSource != ":memory:" &&
            !Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.GetFullPath(Path.Combine(contentRootPath, builder.DataSource));
        }
        return builder.ToString();
    }
}
