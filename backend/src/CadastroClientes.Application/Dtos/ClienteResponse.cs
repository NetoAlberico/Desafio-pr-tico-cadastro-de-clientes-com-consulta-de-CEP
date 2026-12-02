using CadastroClientes.Domain.Entities;

namespace CadastroClientes.Application.Dtos;

public sealed record ClienteResponse(
    int Id,
    string Nome,
    string Telefone,
    string Cep,
    string Logradouro,
    string Numero,
    string? Complemento,
    string? Bairro,
    string Cidade,
    string Uf,
    DateTime DataCadastro)
{
    public static ClienteResponse DeEntidade(Cliente c) => new(
        c.Id, c.Nome, c.Telefone, c.Cep, c.Logradouro, c.Numero,
        c.Complemento, c.Bairro, c.Cidade, c.Uf, c.DataCadastro);
}
