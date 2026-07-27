namespace MOR.Application.Models.Responses.Reports;

public record BookingSummaryReportResponse
{
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public int BookingCount { get; init; }
    public decimal BookedHours { get; init; }
    public decimal TotalRevenue { get; init; }
    public decimal AverageBookingValue { get; init; }
}
