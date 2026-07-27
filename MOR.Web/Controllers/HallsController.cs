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

    [HttpPost]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateHallCommand command)
    {
        return Ok(await hallService.CreateHallAsync(command));
    }

    [HttpPut]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Update([FromBody] UpdateHallCommand command)
    {
        await hallService.UpdateHallAsync(command);
        return Ok();
    }
    
    [HttpDelete("{id}")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await hallService.DeleteHallAsync(id);
        return Ok();
    }
    
    [HttpGet]
    public async Task<ActionResult<ICollection<HallDto>>> Get([FromQuery] GetHallsQuery query)
    {
        return Ok(await hallService.GetHallsAsync(query));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HallDto>> Get(Guid id)
    {
        var hall = await hallService.FindHallAsync(id);

        if (hall == null)
        {
            return NotFound();
        }
        
        return Ok(hall);
    }

    [HttpGet("{hallId}/services")]
    public async Task<ActionResult<ICollection<ExtraDto>>> GetExtras(Guid hallId)
    {
        return Ok(await hallService.GetHallExtrasAsync(hallId));
    }
}