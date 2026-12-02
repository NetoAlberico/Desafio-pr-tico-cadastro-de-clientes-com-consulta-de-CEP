using CadastroClientes.Application.Dtos;

namespace CadastroClientes.Application.Abstractions;

/// <summary>
/// Porta para o serviço externo de CEP (implementada na Infrastructure).
/// </summary>
public interface IProvedorCep
{
    /// <summary>
    /// Busca o endereço de um CEP já validado (8 dígitos).
    /// Retorna <c>null</c> quando o CEP não existe.
    /// Lança <see cref="ProvedorCepIndisponivelException"/> quando o serviço falha.
    /// </summary>
    Task<EnderecoDto?> BuscarAsync(string cep, CancellationToken ct = default);
}

public sealed class ProvedorCepIndisponivelException(string mensagem, Exception? interna = null)
    : Exception(mensagem, interna);
