using CadastroClientes.Domain.Entities;

namespace CadastroClientes.Application.Abstractions;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken ct = default);
    Task<Cliente?> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task AdicionarAsync(Cliente cliente, CancellationToken ct = default);
}
