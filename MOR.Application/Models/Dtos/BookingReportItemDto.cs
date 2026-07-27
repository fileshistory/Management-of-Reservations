namespace MOR.Application.Models.Dtos;

public record BookingReportItem(Guid HallId, TimeOnly StartTime, TimeOnly EndTime, decimal TotalPrice)
{
    
}