using GroupBooking.Application.UmrahPackages.Commands.CreateUmrahPackage;
using GroupBooking.Application.UmrahPackages.Commands.DeleteUmrahPackage;
using GroupBooking.Application.UmrahPackages.Commands.UpdateUmrahPackage;
using GroupBooking.Application.UmrahPackages.Queries.GetUmrahPackageById;
using GroupBooking.Application.UmrahPackages.Queries.GetUmrahPackages;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GroupBooking.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UmrahPackagesController : ControllerBase
{
    private readonly IMediator _mediator;

    public UmrahPackagesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetUmrahPackagesQuery { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetUmrahPackageByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUmrahPackageCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUmrahPackageCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteUmrahPackageCommand(id));
        return NoContent();
    }
}
