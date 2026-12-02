using CadastroClientes.Application.Abstractions;
using CadastroClientes.Application.Common;
using CadastroClientes.Application.Dtos;
using CadastroClientes.Application.Validation;
using CadastroClientes.Domain.Entities;

namespace CadastroClientes.Application.Services;

public sealed class ClienteService(IClienteRepository repositorio) : IClienteService
{
    public async Task<IReadOnlyList<ClienteResponse>> ListarAsync(CancellationToken ct = default)
    {
        var clientes = await repositorio.ListarAsync(ct);
        return clientes.Select(ClienteResponse.DeEntidade).ToList();
    }

    public async Task<ClienteResponse?> ObterAsync(int id, CancellationToken ct = default)
    {
        var cliente = await repositorio.ObterPorIdAsync(id, ct);
        return cliente is null ? null : ClienteResponse.DeEntidade(cliente);
    }

    public async Task<ResultadoCadastro> CadastrarAsync(CriarClienteRequest request, CancellationToken ct = default)
    {
        var erros = ClienteValidator.Validar(request);
        if (erros.Count > 0)
            return ResultadoCadastro.Invalido(erros);

        // Normalização: telefone e CEP só com dígitos, textos sem espaços nas pontas,
        // UF em maiúsculas e campos opcionais vazios gravados como null.
        var cliente = new Cliente(
            nome: request.Nome!.Trim(),
            telefone: Formatos.SomenteDigitos(request.Telefone),
            cep: Formatos.SomenteDigitos(request.Cep),
            logradouro: request.Logradouro!.Trim(),
            numero: request.Numero!.Trim(),
            complemento: VazioParaNulo(request.Complemento),
            bairro: VazioParaNulo(request.Bairro),
            cidade: request.Cidade!.Trim(),
            uf: request.Uf!.Trim().ToUpperInvariant());

        await repositorio.AdicionarAsync(cliente, ct);
        return ResultadoCadastro.Ok(ClienteResponse.DeEntidade(cliente));
    }

    private static string? VazioParaNulo(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
