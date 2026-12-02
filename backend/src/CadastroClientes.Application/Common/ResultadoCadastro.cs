using CadastroClientes.Application.Dtos;

namespace CadastroClientes.Application.Common;

public sealed record ResultadoCadastro(ClienteResponse? Cliente, IDictionary<string, string[]> Erros)
{
    public bool Sucesso => Cliente is not null;

    public static ResultadoCadastro Ok(ClienteResponse cliente) =>
        new(cliente, new Dictionary<string, string[]>());

    public static ResultadoCadastro Invalido(IDictionary<string, string[]> erros) =>
        new(null, erros);
}
