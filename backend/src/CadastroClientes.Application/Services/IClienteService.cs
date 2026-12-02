using CadastroClientes.Application.Common;
using CadastroClientes.Application.Dtos;

namespace CadastroClientes.Application.Services;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteResponse>> ListarAsync(CancellationToken ct = default);
    Task<ClienteResponse?> ObterAsync(int id, CancellationToken ct = default);
    Task<ResultadoCadastro> CadastrarAsync(CriarClienteRequest request, CancellationToken ct = default);
}
