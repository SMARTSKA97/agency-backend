using Application.Leads.Commands.CreateLead;
using Application.Leads.Queries.GetLeads;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeadsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeadsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetLeads()
    {
        var leads = await _mediator.Send(new GetLeadsQuery());
        return Ok(leads);
    }

    [HttpPost]
    public async Task<IActionResult> CreateLead([FromBody] CreateLeadCommand command)
    {
        var leadId = await _mediator.Send(command);
        return Ok(new { Id = leadId });
    }
}