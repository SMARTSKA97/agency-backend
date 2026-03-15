using Application.Clients.Commands.CreateClient;
using Application.Clients.Queries.GetClients;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize] // This ensures only logged-in users with a valid JWT can access this
[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetClients()
    {
        var clients = await _mediator.Send(new GetClientsQuery());
        return Ok(clients);
    }

    [HttpPost]
    public async Task<IActionResult> CreateClient([FromBody] CreateClientCommand command)
    {
        var clientId = await _mediator.Send(command);
        return Ok(new { Id = clientId });
    }
}