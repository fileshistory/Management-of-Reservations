using MOR.Application.Models.Queries;
using MOR.Application.Models.Responses.Reports;

namespace MOR.Application.Interfaces;

public interface IReportService
{
    Task<BookingSummaryReportResponse> GetBookingSummaryAsync(ReportQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<HallReportResponse>> GetHallsAsync(ReportQuery query, CancellationToken cancellationToken);
}