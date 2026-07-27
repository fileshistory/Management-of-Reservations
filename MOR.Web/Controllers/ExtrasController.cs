using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MOR.Application.Interfaces;
using MOR.Application.Models.Commands.Extra;
using MOR.Application.Models.Dtos;
using MOR.Domain;

namespace MOR.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExtrasController : ControllerBase
{
    private readonly IExtraService extraService;

    public ExtrasController(IExtraService extraService)
    {
        this.extraService = extraService;
    }

    /// <summary>
    /// Creates a new extra service.
    /// </summary>
    /// <param name="command">The data required to create an extra service.</param>
    /// <returns>The identifier of the created extra service.</returns>
    [HttpPost]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateExtraCommand command, CancellationToken cancellationToken)
    {
        return await extraService.Create(command, cancellationToken);
    }

    /// <summary>
    /// Updates an existing extra service.
    /// </summary>
    /// <param name="command">The data required to update an extra service.</param>
    [HttpPut]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Update([FromBody] UpdateExtraCommand command, CancellationToken cancellationToken)
    {
        await extraService.Update(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Deletes an existing extra service.
    /// </summary>
    /// <param name="id">The unique identifier of the extra service.</param>
    [HttpDelete("{id}")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await extraService.Delete(id, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Retrieves all available extra services.
    /// </summary>
    /// <returns>A collection of extra services.</returns>
    [HttpGet]
    public async Task<ActionResult<ICollection<ExtraDto>>> Get(CancellationToken cancellationToken)
    {
        return Ok(await extraService.GetExtrasAsync(cancellationToken));
    }
}