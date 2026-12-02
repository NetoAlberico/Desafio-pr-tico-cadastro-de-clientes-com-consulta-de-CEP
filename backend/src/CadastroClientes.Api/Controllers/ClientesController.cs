using CadastroClientes.Application.Dtos;
using CadastroClientes.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CadastroClientes.Api.Controllers;

[ApiController]
[Route("api/clientes")]
[Produces("application/json")]
public sealed class ClientesController(IClienteService clientes) : ControllerBase
{
    /// <summary>Lista os clientes cadastrados, do mais recente para o mais antigo.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ClienteResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await clientes.ListarAsync(ct));

    /// <summary>Obtém um cliente pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ClienteResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(int id, CancellationToken ct)
    {
        var cliente = await clientes.ObterAsync(id, ct);
        return cliente is null
            ? Problem($"Cliente {id} não encontrado.", statusCode: StatusCodes.Status404NotFound, title: "Não encontrado")
            : Ok(cliente);
    }

    /// <summary>Cadastra um cliente com nome, telefone e endereço completo.</summary>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<ClienteResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cadastrar([FromBody] CriarClienteRequest request, CancellationToken ct)
    {
        var resultado = await clientes.CadastrarAsync(request, ct);

        if (!resultado.Sucesso)
        {
            return ValidationProblem(new ValidationProblemDetails(resultado.Erros)
            {
                Title = "Dados inválidos",
                Detail = "Corrija os campos indicados e tente novamente.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        return CreatedAtAction(nameof(Obter), new { id = resultado.Cliente!.Id }, resultado.Cliente);
    }
}
