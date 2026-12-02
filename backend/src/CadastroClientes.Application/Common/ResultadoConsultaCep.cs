using CadastroClientes.Application.Dtos;

namespace CadastroClientes.Application.Common;

public enum StatusConsultaCep
{
    Encontrado,
    Invalido,
    NaoEncontrado,
    ServicoIndisponivel
}

public sealed record ResultadoConsultaCep(StatusConsultaCep Status, EnderecoDto? Endereco, string? Mensagem)
{
    public static ResultadoConsultaCep Encontrado(EnderecoDto endereco) =>
        new(StatusConsultaCep.Encontrado, endereco, null);

    public static ResultadoConsultaCep Invalido() =>
        new(StatusConsultaCep.Invalido, null, "CEP inválido. Informe 8 dígitos, por exemplo 01310-100.");

    public static ResultadoConsultaCep NaoEncontrado(string cep) =>
        new(StatusConsultaCep.NaoEncontrado, null, $"CEP {Formatos.FormatarCep(cep)} não encontrado. Confira o número digitado.");

    public static ResultadoConsultaCep Indisponivel() =>
        new(StatusConsultaCep.ServicoIndisponivel, null,
            "O serviço de consulta de CEP não respondeu. Tente novamente em instantes ou preencha o endereço manualmente.");
}
