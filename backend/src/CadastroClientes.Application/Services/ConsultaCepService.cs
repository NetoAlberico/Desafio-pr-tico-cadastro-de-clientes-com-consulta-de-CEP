using CadastroClientes.Application.Abstractions;
using CadastroClientes.Application.Common;
using Microsoft.Extensions.Logging;

namespace CadastroClientes.Application.Services;

public sealed class ConsultaCepService(IProvedorCep provedor, ILogger<ConsultaCepService> logger)
    : IConsultaCepService
{
    public async Task<ResultadoConsultaCep> ConsultarAsync(string? cep, CancellationToken ct = default)
    {
        if (!Formatos.CepValido(cep))
            return ResultadoConsultaCep.Invalido();

        var digitos = Formatos.SomenteDigitos(cep);

        try
        {
            var endereco = await provedor.BuscarAsync(digitos, ct);
            return endereco is null
                ? ResultadoConsultaCep.NaoEncontrado(digitos)
                : ResultadoConsultaCep.Encontrado(endereco);
        }
        catch (ProvedorCepIndisponivelException ex)
        {
            logger.LogWarning(ex, "Falha ao consultar o CEP {Cep} no serviço externo", digitos);
            return ResultadoConsultaCep.Indisponivel();
        }
    }
}
