using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MOR.Application.Interfaces;
using MOR.Application.Models.Commands.Hall;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Queries;
using MOR.Domain;

namespace MOR.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HallsController : ControllerBase
{
    private readonly IHallService hallService;

    public HallsController(IHallService hallService)
    {
        this.hallService = hallService;
    }

    /// <summary>
    /// Creates a new hall.
    /// </summary>
    /// <returns>The identifier of the created hall.</returns>
    [HttpPost]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateHallCommand command, CancellationToken cancellationToken)
    {
        return Ok(await hallService.CreateHallAsync(command, cancellationToken));
    }

    /// <summary>
    /// Updates an existing hall.
    /// </summary>
    [HttpPut]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Update([FromBody] UpdateHallCommand command, CancellationToken cancellationToken)
    {
        await hallService.UpdateHallAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Deletes an existing hall.
    /// </summary>
    /// <param name="id">The unique identifier of the hall to delete.</param>
    [HttpDelete("{id}")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await hallService.DeleteHallAsync(id, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Retrieves a collection of halls with optional filtering and pagination.
    /// </summary>
    /// <param name="query">
    /// Filtering parameters such as capacity, availability date, time range,
    /// selected extras, and pagination settings.
    /// </param>
    /// <returns>A collection of halls matching the specified criteria.</returns>
    [HttpGet]
    public async Task<ActionResult<ICollection<HallDto>>> Get([FromQuery] GetHallsQuery query, CancellationToken cancellationToken)
    {
        return Ok(await hallService.GetHallsAsync(query, cancellationToken));
    }

    /// <summary>
    /// Retrieves a hall by its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the hall.</param>
    /// <returns>The requested hall.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<HallDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var hall = await hallService.FindHallAsync(id, cancellationToken);

        if (hall == null)
        {
            return NotFound();
        }

        return Ok(hall);
    }

    /// <summary>
    /// Retrieves all extra services available for a specific hall.
    /// </summary>
    /// <param name="hallId">The unique identifier of the hall.</param>
    /// <returns>A collection of extra services available for the hall.</returns>
    [HttpGet("{hallId}/services")]
    public async Task<ActionResult<ICollection<ExtraDto>>> GetExtras(Guid hallId, CancellationToken cancellationToken)
    {
        return Ok(await hallService.GetHallExtrasAsync(hallId, cancellationToken));
    }
}
