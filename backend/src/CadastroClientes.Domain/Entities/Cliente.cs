namespace CadastroClientes.Domain.Entities;

/// <summary>
/// Cliente cadastrado com seu endereço.
/// Telefone e CEP são armazenados apenas com dígitos.
/// </summary>
public class Cliente
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Telefone { get; private set; } = string.Empty;
    public string Cep { get; private set; } = string.Empty;
    public string Logradouro { get; private set; } = string.Empty;
    public string Numero { get; private set; } = string.Empty;
    public string? Complemento { get; private set; }
    public string? Bairro { get; private set; }
    public string Cidade { get; private set; } = string.Empty;
    public string Uf { get; private set; } = string.Empty;
    public DateTime DataCadastro { get; private set; }

    // Construtor usado pelo EF Core.
    private Cliente() { }

    public Cliente(
        string nome,
        string telefone,
        string cep,
        string logradouro,
        string numero,
        string? complemento,
        string? bairro,
        string cidade,
        string uf)
    {
        Nome = nome;
        Telefone = telefone;
        Cep = cep;
        Logradouro = logradouro;
        Numero = numero;
        Complemento = complemento;
        Bairro = bairro;
        Cidade = cidade;
        Uf = uf;
        DataCadastro = DateTime.UtcNow;
    }
}
