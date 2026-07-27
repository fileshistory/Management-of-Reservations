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

    /// <summary>
    /// Retrieves a summary report of bookings.
    ///
    /// The report provides aggregated information about bookings based on
    /// the specified filtering criteria.
    /// </summary>
    /// <param name="query">The parameters used to filter the report data.</param>
    /// <returns>A summary report containing booking statistics.</returns>
    [HttpGet("summary")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<BookingSummaryReportResponse>> GetSummary([FromQuery] ReportQuery query, CancellationToken cancellationToken)
    {
        return Ok(await reportService.GetBookingSummaryAsync(query, cancellationToken));
    }

    /// <summary>
    /// Retrieves a report containing hall-related statistics.
    ///
    /// The report provides information about halls based on the specified
    /// filtering criteria.
    /// </summary>
    /// <param name="query">The parameters used to filter the report data.</param>
    /// <returns>A collection of hall reports.</returns>
    [HttpGet("halls")]
    [Authorize(Roles = DomainSettings.Roles.Admin)]
    public async Task<ActionResult<IReadOnlyCollection<HallReportResponse>>> GetHalls([FromQuery] ReportQuery query, CancellationToken cancellationToken)
    {
        return Ok(await reportService.GetHallsAsync(query, cancellationToken));
    }
}