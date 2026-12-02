using CadastroClientes.Application.Abstractions;
using CadastroClientes.Application.Dtos;
using CadastroClientes.Application.Services;
using CadastroClientes.Domain.Entities;

namespace CadastroClientes.Tests;

public class ClienteServiceTests
{
    private static CriarClienteRequest RequestValido() => new()
    {
        Nome = "  Maria da Silva ",
        Telefone = "(11) 98765-4321",
        Cep = "01310-100",
        Logradouro = "Avenida Paulista",
        Numero = "1578",
        Complemento = "  ",
        Bairro = "Bela Vista",
        Cidade = "São Paulo",
        Uf = "sp"
    };

    [Fact]
    public async Task Cadastrar_ComDadosValidos_NormalizaESalva()
    {
        var repo = new RepositorioEmMemoria();
        var service = new ClienteService(repo);

        var resultado = await service.CadastrarAsync(RequestValido());

        Assert.True(resultado.Sucesso);
        var salvo = Assert.Single(repo.Itens);
        Assert.Equal("Maria da Silva", salvo.Nome);
        Assert.Equal("11987654321", salvo.Telefone);
        Assert.Equal("01310100", salvo.Cep);
        Assert.Equal("SP", salvo.Uf);
        Assert.Null(salvo.Complemento);
    }

    [Fact]
    public async Task Cadastrar_ComDadosInvalidos_DevolveErrosPorCampoENaoSalva()
    {
        var repo = new RepositorioEmMemoria();
        var service = new ClienteService(repo);
        var request = RequestValido();
        request.Nome = "";
        request.Telefone = "123";
        request.Cep = "abc";
        request.Uf = "XX";

        var resultado = await service.CadastrarAsync(request);

        Assert.False(resultado.Sucesso);
        Assert.Contains("nome", resultado.Erros.Keys);
        Assert.Contains("telefone", resultado.Erros.Keys);
        Assert.Contains("cep", resultado.Erros.Keys);
        Assert.Contains("uf", resultado.Erros.Keys);
        Assert.Empty(repo.Itens);
    }

    [Fact]
    public async Task Cadastrar_SemNumero_ExigeNumero()
    {
        var request = RequestValido();
        request.Numero = null;

        var resultado = await new ClienteService(new RepositorioEmMemoria()).CadastrarAsync(request);

        Assert.Contains("numero", resultado.Erros.Keys);
    }

    private sealed class RepositorioEmMemoria : IClienteRepository
    {
        public List<Cliente> Itens { get; } = [];

        public Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<Cliente>>(Itens);

        public Task<Cliente?> ObterPorIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(Itens.FirstOrDefault(c => c.Id == id));

        public Task AdicionarAsync(Cliente cliente, CancellationToken ct = default)
        {
            Itens.Add(cliente);
            return Task.CompletedTask;
        }
    }
}
