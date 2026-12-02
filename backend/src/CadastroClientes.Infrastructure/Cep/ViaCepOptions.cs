namespace CadastroClientes.Infrastructure.Cep;

public sealed class ViaCepOptions
{
    public const string Secao = "ViaCep";

    public string BaseUrl { get; set; } = "https://viacep.com.br/";
    public int TimeoutSegundos { get; set; } = 5;
}
