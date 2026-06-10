using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiApp.Application.Features.TicketPurchases.Commands.BuyTicket;

namespace MiApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketPurchasesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketPurchasesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Comprar tickets de un evento
    /// </summary>
    [HttpPost("buy")]
    public async Task<IActionResult> BuyTickets([FromBody] BuyTicketCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(new 
            { 
                message = "Tickets comprados exitosamente",
                purchase = result
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
