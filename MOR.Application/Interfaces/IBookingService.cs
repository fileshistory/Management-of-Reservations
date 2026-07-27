using MOR.Application.Models.Commands.Booking;
using MOR.Application.Models.Responses;

namespace MOR.Application.Interfaces;

public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(Guid userId, CreateBookingCommand command, CancellationToken cancellationToken);
}