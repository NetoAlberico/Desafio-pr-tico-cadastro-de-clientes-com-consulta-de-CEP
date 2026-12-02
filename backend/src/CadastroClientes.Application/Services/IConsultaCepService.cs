using CadastroClientes.Application.Common;

namespace CadastroClientes.Application.Services;

public interface IConsultaCepService
{
    Task<ResultadoConsultaCep> ConsultarAsync(string? cep, CancellationToken ct = default);
}
