using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MOR.Application.Interfaces;
using MOR.Application.Models.Queries;
using MOR.Application.Models.Responses.Reports;
using MOR.Domain;

namespace MOR.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class ReportController : ControllerBase
{
    private readonly IReportService reportService;

    public ReportController(IReportService reportService)
    {
        this.reportService = reportService;
    }

    [HttpGet("summary")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<BookingSummaryReportResponse>> GetSummary([FromQuery] ReportQuery query)
    {
        return Ok(await reportService.GetBookingSummaryAsync(query));
    }

    [HttpGet("halls")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<IReadOnlyCollection<HallReportResponse>>> GetHalls([FromQuery] ReportQuery query)
    {
        return Ok(await reportService.GetHallsAsync(query));
    }
}
