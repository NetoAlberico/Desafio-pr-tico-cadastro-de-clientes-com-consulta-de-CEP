using CadastroClientes.Application.Common;

namespace CadastroClientes.Tests;

public class FormatosTests
{
    [Theory]
    [InlineData("01310100")]
    [InlineData("01310-100")]
    [InlineData(" 01310-100 ")]
    public void CepValido_AceitaFormatosComESemMascara(string cep) =>
        Assert.True(Formatos.CepValido(cep));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("01310.100")]
    [InlineData("abcde-fgh")]
    public void CepValido_RecusaFormatosInvalidos(string? cep) =>
        Assert.False(Formatos.CepValido(cep));

    [Theory]
    [InlineData("(11) 98765-4321")]
    [InlineData("11987654321")]
    [InlineData("(21) 3456-7890")]
    [InlineData("2134567890")]
    public void TelefoneValido_AceitaCelularEFixoComDdd(string telefone) =>
        Assert.True(Formatos.TelefoneValido(telefone));

    [Theory]
    [InlineData("98765-4321")]       // sem DDD
    [InlineData("(01) 98765-4321")]  // DDD inválido
    [InlineData("(11) 88765-4321")]  // 11 dígitos sem o 9
    [InlineData("(11) 9876-5432")]   // fixo começando com 9
    [InlineData("(11) 98765-432a")]  // letra
    [InlineData("")]
    public void TelefoneValido_RecusaFormatosInvalidos(string telefone) =>
        Assert.False(Formatos.TelefoneValido(telefone));
}
