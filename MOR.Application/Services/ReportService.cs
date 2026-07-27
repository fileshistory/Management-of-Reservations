using Microsoft.EntityFrameworkCore;
using MOR.Application.Interfaces;
using MOR.Application.Interfaces.Data;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Queries;
using MOR.Application.Models.Responses.Reports;

namespace MOR.Application.Services;

public class ReportService(IApplicationDbContext dbContext) : IReportService
{
    public async Task<BookingSummaryReportResponse> GetBookingSummaryAsync(ReportQuery query, CancellationToken cancellationToken)
    {
        var bookings = await GetBookingsAsync(query, cancellationToken);
        var totalRevenue = bookings.Sum(x => x.TotalPrice);

        return new BookingSummaryReportResponse
        {
            From = query.From,
            To = query.To,
            BookingCount = bookings.Count,
            BookedHours = bookings.Sum(x => (decimal)(x.EndTime - x.StartTime).TotalHours),
            TotalRevenue = totalRevenue,
            AverageBookingValue = bookings.Count == 0 ? 0 : totalRevenue / bookings.Count
        };
    }

    public async Task<IReadOnlyCollection<HallReportResponse>> GetHallsAsync(ReportQuery query, CancellationToken cancellationToken)
    {
        var halls = await dbContext.Halls
            .AsNoTracking()
            .Select(x => new { x.Id, Name = x.Name ?? string.Empty })
            .ToListAsync(cancellationToken);

        var bookingsByHall = (await GetBookingsAsync(query, cancellationToken))
            .GroupBy(x => x.HallId)
            .ToDictionary(x => x.Key, x => x.ToList());

        return halls
            .Select(hall =>
            {
                var bookings = bookingsByHall.GetValueOrDefault(hall.Id, []);
                var totalRevenue = bookings.Sum(x => x.TotalPrice);

                return new HallReportResponse
                {
                    HallId = hall.Id,
                    HallName = hall.Name,
                    BookingCount = bookings.Count,
                    BookedHours = bookings.Sum(x => (decimal)(x.EndTime - x.StartTime).TotalHours),
                    TotalRevenue = totalRevenue,
                    AverageBookingValue = bookings.Count == 0 ? 0 : totalRevenue / bookings.Count
                };
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ThenBy(x => x.HallName)
            .ToList();
    }

    private Task<List<BookingReportItem>> GetBookingsAsync(ReportQuery query, CancellationToken cancellationToken) =>
        dbContext.BookingHalls
            .AsNoTracking()
            .Where(x => x.Date >= query.From && x.Date <= query.To)
            .Select(x => new BookingReportItem(
                x.HallId,
                x.StartTime,
                x.EndTime,
                x.TotalPrice))
            .ToListAsync(cancellationToken);
}
