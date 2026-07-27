namespace MOR.Application.Models.Responses.Reports;

public record HallReportResponse
{
    public Guid HallId { get; init; }
    public string HallName { get; init; } = string.Empty;
    public int BookingCount { get; init; }
    public decimal BookedHours { get; init; }
    public decimal TotalRevenue { get; init; }
    public decimal AverageBookingValue { get; init; }
}
