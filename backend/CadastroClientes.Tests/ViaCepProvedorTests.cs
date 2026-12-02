using System.Net;
using System.Text;
using CadastroClientes.Application.Abstractions;
using CadastroClientes.Infrastructure.Cep;

namespace CadastroClientes.Tests;

public class ViaCepProvedorTests
{
    private static ViaCepProvedor Criar(Func<HttpRequestMessage, HttpResponseMessage> responder) =>
        new(new HttpClient(new HandlerFalso(responder)) { BaseAddress = new Uri("https://viacep.com.br/") });

    private static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    [Fact]
    public async Task CepEncontrado_MapeiaCampos()
    {
        Uri? chamada = null;
        var provedor = Criar(req =>
        {
            chamada = req.RequestUri;
            return Json("""
                {"cep":"01310-100","logradouro":"Avenida Paulista","complemento":"de 1047 a 1865 - lado ímpar",
                 "bairro":"Bela Vista","localidade":"São Paulo","uf":"SP","ibge":"3550308"}
                """);
        });

        var endereco = await provedor.BuscarAsync("01310100");

        Assert.NotNull(endereco);
        Assert.Equal("https://viacep.com.br/ws/01310100/json/", chamada!.ToString());
        Assert.Equal("Avenida Paulista", endereco.Logradouro);
        Assert.Equal("Bela Vista", endereco.Bairro);
        Assert.Equal("São Paulo", endereco.Cidade);
        Assert.Equal("SP", endereco.Uf);
    }

    [Theory]
    [InlineData("""{"erro": true}""")]
    [InlineData("""{"erro": "true"}""")]
    public async Task CepInexistente_RetornaNulo(string corpo)
    {
        var endereco = await Criar(_ => Json(corpo)).BuscarAsync("99999999");
        Assert.Null(endereco);
    }

    [Fact]
    public async Task ErroDoServidor_LancaIndisponivel()
    {
        var provedor = Criar(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        await Assert.ThrowsAsync<ProvedorCepIndisponivelException>(() => provedor.BuscarAsync("01310100"));
    }

    [Fact]
    public async Task FalhaDeRede_LancaIndisponivel()
    {
        var provedor = Criar(_ => throw new HttpRequestException("sem conexão"));
        await Assert.ThrowsAsync<ProvedorCepIndisponivelException>(() => provedor.BuscarAsync("01310100"));
    }

    [Fact]
    public async Task Timeout_LancaIndisponivel()
    {
        var provedor = Criar(_ => throw new TaskCanceledException("timeout"));
        await Assert.ThrowsAsync<ProvedorCepIndisponivelException>(() => provedor.BuscarAsync("01310100"));
    }

    [Fact]
    public async Task RespostaQueNaoEJson_LancaIndisponivel()
    {
        var provedor = Criar(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("<html>erro</html>", Encoding.UTF8, "application/json")
        });
        await Assert.ThrowsAsync<ProvedorCepIndisponivelException>(() => provedor.BuscarAsync("01310100"));
    }

    private sealed class HandlerFalso(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(responder(request));
    }
}
