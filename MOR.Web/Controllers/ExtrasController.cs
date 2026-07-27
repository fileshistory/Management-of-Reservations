using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MOR.Application.Interfaces;
using MOR.Application.Models.Commands.Extra;
using MOR.Application.Models.Dtos;
using MOR.Domain;

namespace MOR.Web.Controllers;

[ApiController]
[Route("services")]
public class ExtrasController : ControllerBase
{
    private readonly IExtraService extraService;

    public ExtrasController(IExtraService extraService)
    {
        this.extraService = extraService;
    }

    [HttpPost]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateExtraCommand command)
    {
        return await extraService.Create(command);
    }
    
    [HttpPut]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Update([FromBody] UpdateExtraCommand command)
    {
        await extraService.Update(command);
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await extraService.Delete(id);
        return Ok();
    }
    
    [HttpGet]
    public async Task<ActionResult<ICollection<ExtraDto>>> Get()
    {
        return Ok(await extraService.GetExtrasAsync());
    }
}