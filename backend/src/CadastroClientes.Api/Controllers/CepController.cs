using CadastroClientes.Application.Common;
using CadastroClientes.Application.Dtos;
using CadastroClientes.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CadastroClientes.Api.Controllers;

[ApiController]
[Route("api/cep")]
[Produces("application/json")]
public sealed class CepController(IConsultaCepService consultaCep) : ControllerBase
{
    /// <summary>Consulta o endereço de um CEP no serviço externo (ViaCEP).</summary>
    [HttpGet("{cep}")]
    [ProducesResponseType<EnderecoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Consultar(string cep, CancellationToken ct)
    {
        var resultado = await consultaCep.ConsultarAsync(cep, ct);

        return resultado.Status switch
        {
            StatusConsultaCep.Encontrado => Ok(resultado.Endereco),
            StatusConsultaCep.Invalido => Problem(resultado.Mensagem, statusCode: StatusCodes.Status400BadRequest, title: "CEP inválido"),
            StatusConsultaCep.NaoEncontrado => Problem(resultado.Mensagem, statusCode: StatusCodes.Status404NotFound, title: "CEP não encontrado"),
            _ => Problem(resultado.Mensagem, statusCode: StatusCodes.Status503ServiceUnavailable, title: "Serviço de CEP indisponível")
        };
    }
}
