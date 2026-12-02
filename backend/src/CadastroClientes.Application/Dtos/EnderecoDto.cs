namespace CadastroClientes.Application.Dtos;

/// <summary>Endereço devolvido pela consulta de CEP.</summary>
public sealed record EnderecoDto(
    string Cep,
    string Logradouro,
    string Bairro,
    string Cidade,
    string Uf);
