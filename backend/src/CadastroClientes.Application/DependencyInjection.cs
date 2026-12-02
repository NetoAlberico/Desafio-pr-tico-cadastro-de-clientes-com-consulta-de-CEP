using CadastroClientes.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CadastroClientes.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IConsultaCepService, ConsultaCepService>();
        return services;
    }
}
