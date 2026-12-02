using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CadastroClientes.Application.Abstractions;
using CadastroClientes.Application.Dtos;

namespace CadastroClientes.Infrastructure.Cep;

/// <summary>
/// Cliente HTTP tipado para o ViaCEP (https://viacep.com.br).
/// O <see cref="HttpClient"/> é criado e gerenciado pelo IHttpClientFactory.
/// </summary>
public sealed class ViaCepProvedor(HttpClient http) : IProvedorCep
{
    public async Task<EnderecoDto?> BuscarAsync(string cep, CancellationToken ct = default)
    {
        HttpResponseMessage resposta;
        try
        {
            resposta = await http.GetAsync($"ws/{cep}/json/", ct);
        }
        catch (HttpRequestException ex)
        {
            throw new ProvedorCepIndisponivelException("Não foi possível conectar ao ViaCEP.", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new ProvedorCepIndisponivelException("O ViaCEP excedeu o tempo limite de resposta.", ex);
        }

        using (resposta)
        {
            // O ViaCEP responde 400 quando o formato do CEP é recusado.
            if (resposta.StatusCode == HttpStatusCode.BadRequest)
                return null;

            if (!resposta.IsSuccessStatusCode)
                throw new ProvedorCepIndisponivelException(
                    $"O ViaCEP respondeu com status {(int)resposta.StatusCode}.");

            ViaCepResposta? dados;
            try
            {
                dados = await resposta.Content.ReadFromJsonAsync<ViaCepResposta>(ct);
            }
            catch (JsonException ex)
            {
                throw new ProvedorCepIndisponivelException("O ViaCEP devolveu uma resposta em formato inesperado.", ex);
            }
            catch (NotSupportedException ex) // content-type diferente de JSON
            {
                throw new ProvedorCepIndisponivelException("O ViaCEP devolveu uma resposta em formato inesperado.", ex);
            }

            if (dados is null || dados.IndicaErro)
                return null;

            return new EnderecoDto(
                Cep: cep,
                Logradouro: dados.Logradouro ?? string.Empty,
                Bairro: dados.Bairro ?? string.Empty,
                Cidade: dados.Localidade ?? string.Empty,
                Uf: dados.Uf ?? string.Empty);
        }
    }

    private sealed class ViaCepResposta
    {
        [JsonPropertyName("logradouro")] public string? Logradouro { get; init; }
        [JsonPropertyName("bairro")] public string? Bairro { get; init; }
        [JsonPropertyName("localidade")] public string? Localidade { get; init; }
        [JsonPropertyName("uf")] public string? Uf { get; init; }

        // CEP inexistente: o ViaCEP devolve 200 com {"erro": true} (ou "true" na versão atual).
        [JsonPropertyName("erro")] public JsonElement Erro { get; init; }

        public bool IndicaErro =>
            Erro.ValueKind == JsonValueKind.True ||
            (Erro.ValueKind == JsonValueKind.String &&
             string.Equals(Erro.GetString(), "true", StringComparison.OrdinalIgnoreCase));
    }
}
