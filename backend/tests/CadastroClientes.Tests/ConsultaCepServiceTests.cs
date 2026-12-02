using CadastroClientes.Application.Abstractions;
using CadastroClientes.Application.Common;
using CadastroClientes.Application.Dtos;
using CadastroClientes.Application.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace CadastroClientes.Tests;

public class ConsultaCepServiceTests
{
    private static ConsultaCepService Criar(IProvedorCep provedor) =>
        new(provedor, NullLogger<ConsultaCepService>.Instance);

    [Fact]
    public async Task CepComFormatoInvalido_NaoChamaOProvedor()
    {
        var provedor = new ProvedorFalso(_ => throw new InvalidOperationException("não deveria ser chamado"));

        var resultado = await Criar(provedor).ConsultarAsync("123");

        Assert.Equal(StatusConsultaCep.Invalido, resultado.Status);
    }

    [Fact]
    public async Task CepEncontrado_RemoveMascaraAntesDeConsultar()
    {
        string? consultado = null;
        var provedor = new ProvedorFalso(cep =>
        {
            consultado = cep;
            return new EnderecoDto(cep, "Avenida Paulista", "Bela Vista", "São Paulo", "SP");
        });

        var resultado = await Criar(provedor).ConsultarAsync("01310-100");

        Assert.Equal(StatusConsultaCep.Encontrado, resultado.Status);
        Assert.Equal("01310100", consultado);
        Assert.Equal("São Paulo", resultado.Endereco!.Cidade);
    }

    [Fact]
    public async Task CepInexistente_RetornaNaoEncontrado()
    {
        var resultado = await Criar(new ProvedorFalso(_ => null)).ConsultarAsync("99999999");

        Assert.Equal(StatusConsultaCep.NaoEncontrado, resultado.Status);
        Assert.Contains("99999-999", resultado.Mensagem);
    }

    [Fact]
    public async Task FalhaDoProvedor_RetornaServicoIndisponivel()
    {
        var provedor = new ProvedorFalso(_ => throw new ProvedorCepIndisponivelException("fora do ar"));

        var resultado = await Criar(provedor).ConsultarAsync("01310100");

        Assert.Equal(StatusConsultaCep.ServicoIndisponivel, resultado.Status);
    }

    private sealed class ProvedorFalso(Func<string, EnderecoDto?> resposta) : IProvedorCep
    {
        public Task<EnderecoDto?> BuscarAsync(string cep, CancellationToken ct = default) =>
            Task.FromResult(resposta(cep));
    }
}
