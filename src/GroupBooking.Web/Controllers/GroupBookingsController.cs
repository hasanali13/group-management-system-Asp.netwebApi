using GroupBooking.Application.GroupBookings.Commands.CreateGroupBooking;
using GroupBooking.Application.GroupBookings.Commands.DeleteGroupBooking;
using GroupBooking.Application.GroupBookings.Commands.UpdateGroupBooking;
using GroupBooking.Application.GroupBookings.Queries.GetGroupBookingById;
using GroupBooking.Application.GroupBookings.Queries.GetGroupBookings;
using GroupBooking.Application.Passengers.Commands.CreatePassenger;
using GroupBooking.Application.Passengers.Commands.DeletePassenger;
using GroupBooking.Application.Passengers.Commands.UpdatePassenger;
using GroupBooking.Application.Passengers.Queries.GetPassengerById;
using GroupBooking.Application.Passengers.Queries.GetPassengers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GroupBooking.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupBookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GroupBookingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // --- Group Bookings ---

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetGroupBookingsQuery { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetGroupBookingByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupBookingCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGroupBookingCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteGroupBookingCommand(id));
        return NoContent();
    }

    // --- Passengers (nested under group bookings) ---

    [HttpGet("{groupId:guid}/passengers")]
    public async Task<IActionResult> GetPassengers(Guid groupId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetPassengersQuery
        {
            GroupBookingId = groupId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{groupId:guid}/passengers/{passengerId:guid}")]
    public async Task<IActionResult> GetPassengerById(Guid groupId, Guid passengerId)
    {
        var result = await _mediator.Send(new GetPassengerByIdQuery(passengerId));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{groupId:guid}/passengers")]
    public async Task<IActionResult> CreatePassenger(Guid groupId, [FromBody] CreatePassengerCommand command)
    {
        command.GroupBookingId = groupId;
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetPassengerById), new { groupId, passengerId = id }, new { id });
    }

    [HttpPut("{groupId:guid}/passengers/{passengerId:guid}")]
    public async Task<IActionResult> UpdatePassenger(Guid groupId, Guid passengerId, [FromBody] UpdatePassengerCommand command)
    {
        command.Id = passengerId;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{groupId:guid}/passengers/{passengerId:guid}")]
    public async Task<IActionResult> DeletePassenger(Guid groupId, Guid passengerId)
    {
        await _mediator.Send(new DeletePassengerCommand(passengerId));
        return NoContent();
    }
}
