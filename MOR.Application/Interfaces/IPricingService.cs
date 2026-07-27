using MOR.Application.Models.Commands.Booking;
using MOR.Application.Models.Dtos;

namespace MOR.Application.Interfaces;

public interface IPricingService
{
    Task<decimal> CalculatePriceAsync(HallDto hall, CreateBookingCommand command, CancellationToken cancellationToken);
}