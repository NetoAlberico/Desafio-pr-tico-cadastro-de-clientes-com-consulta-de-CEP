using CadastroClientes.Application.Abstractions;
using CadastroClientes.Domain.Entities;
using CadastroClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CadastroClientes.Infrastructure.Repositories;

public sealed class ClienteRepository(AppDbContext db) : IClienteRepository
{
    public async Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken ct = default) =>
        await db.Clientes
            .AsNoTracking()
            .OrderByDescending(c => c.Id)
            .ToListAsync(ct);

    public Task<Cliente?> ObterPorIdAsync(int id, CancellationToken ct = default) =>
        db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task AdicionarAsync(Cliente cliente, CancellationToken ct = default)
    {
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync(ct);
    }
}
