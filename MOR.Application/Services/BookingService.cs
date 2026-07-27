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
            throw new BadRequestException("Hall not found");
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

        var services = hall
            .HallsExtrasPrices
            .Where(s => s.HallId == command.HallId && command.ExtrasIds.Contains(s.ExtraId))
            .ToList();

        if (services.Count != command.ExtrasIds.Count)
        {
            throw new BadRequestException("Some services were not found");
        }
        
        foreach (var hallServicePrice in services)
        {
            var bookingService = new BookingExtra
            {
                BookingHallId = booking.Id,
                HallExtraPriceId = hallServicePrice.Id,
            };
            
            dbContext.BookingExtras.Add(bookingService);
        }

        var hallDto = new HallDto
        {
            Id = hall.Id,
            Name = hall.Name,
            Capacity = hall.Capacity,
            HourPrice = hall.HourPrice,
            Extras = hall.HallsExtrasPrices.Select(hsp => new ExtraPriceDto
            {
                Id = hsp.Extra.Id,
                Name = hsp.Extra.Name,
                Price = hsp.Price,
            }),
        };
        
        decimal totalPrice = await pricingService.CalculatePriceAsync(hallDto, command);
        booking.TotalPrice = totalPrice;

        await dbContext.SaveChangesAsync();

        return new BookingResponse
        {
            TotalPrice = totalPrice
        };
    }
}
