namespace CadastroClientes.Application.Dtos;

/// <summary>
/// Dados enviados pelo front-end para cadastrar um cliente.
/// Todas as propriedades são anuláveis de propósito: a validação é feita
/// pelo <c>ClienteValidator</c>, que devolve mensagens em português,
/// em vez da validação implícita do ASP.NET Core.
/// </summary>
public sealed class CriarClienteRequest
{
    public string? Nome { get; set; }
    public string? Telefone { get; set; }
    public string? Cep { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
}
