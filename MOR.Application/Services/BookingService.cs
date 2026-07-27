using Mapster;
using Microsoft.EntityFrameworkCore;
using MOR.Application.Interfaces;
using MOR.Application.Interfaces.Data;
using MOR.Application.Models.Commands.Booking;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Exceptions;
using MOR.Application.Models.Responses;
using MOR.Domain.Entities;

namespace MOR.Application.Services;

public class BookingService : IBookingService
{
    private readonly IApplicationDbContext dbContext;
    private readonly IPricingService pricingService;
    
    public BookingService(IApplicationDbContext dbContext, IPricingService pricingService)
    {
        this.dbContext = dbContext;
        this.pricingService = pricingService;
    }
    
    public async Task<BookingResponse> CreateBookingAsync(Guid userId, CreateBookingCommand command)
    {
        var hall = await dbContext
            .Halls
            .Include(h => h.HallsExtrasPrices)
            .ThenInclude(hallExtraPrice => hallExtraPrice.Extra)
            .FirstOrDefaultAsync(h => h.Id == command.HallId);

        if (hall == null)
        {
            throw new ResourceNotFoundException("Hall not found");
        }
        
        var booking = new BookingHall
        {
            Id = Guid.NewGuid(),
            HallId = hall.Id,
            UserId = userId,
            Date = command.Date,
            StartTime = command.StartTime,
            EndTime = command.EndTime
        };
        
        dbContext.BookingHalls.Add(booking);

        var extras = hall
            .HallsExtrasPrices
            .Where(s => s.HallId == command.HallId && command.ServicesIds.Contains(s.ExtraId))
            .ToList();

        if (extras.Count != command.ServicesIds.Count)
        {
            throw new ResourceNotFoundException("Some services were not found");
        }
        
        foreach (var hallExtraPrice in extras)
        {
            var bookingExtra = new BookingExtra
            {
                BookingHallId = booking.Id,
                HallExtraPriceId = hallExtraPrice.Id,
            };
            
            dbContext.BookingExtras.Add(bookingExtra);
        }
        
        decimal totalPrice = await pricingService.CalculatePriceAsync(hall.Adapt<HallDto>(), command);
        booking.TotalPrice = totalPrice;

        await dbContext.SaveChangesAsync();

        return new BookingResponse
        {
            TotalPrice = totalPrice
        };
    }
}
