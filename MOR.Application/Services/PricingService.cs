using Microsoft.EntityFrameworkCore;
using MOR.Application.Extensions;
using MOR.Application.Interfaces;
using MOR.Application.Interfaces.Data;
using MOR.Application.Models.Commands.Booking;
using MOR.Application.Models.Dtos;

namespace MOR.Application.Services;

public class PricingService : IPricingService
{
    private readonly IApplicationDbContext dbContext;

    public PricingService(IApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    
    public async Task<decimal> CalculatePriceAsync(HallDto hall, CreateBookingCommand command, CancellationToken cancellationToken)
    {
        decimal pricePerMin = hall.HourPrice / TimeSpan.MinutesPerHour;
        
        TimeSpan duration = command.EndTime - command.StartTime;
        
        decimal totalPrice = (decimal)duration.TotalMinutes * pricePerMin;
        
        totalPrice += await CalculateRateRulesAsync(hall, command, cancellationToken);
        totalPrice += await CalcServicesPriceAsync(hall, command, cancellationToken);
        
        return totalPrice;
    }

    private async Task<decimal> CalcServicesPriceAsync(HallDto hall, CreateBookingCommand command, CancellationToken cancellationToken)
    {
        return await dbContext
            .HallExtraPrices
            .Where(x => x.HallId == hall.Id && command.ServicesIds.Contains(x.ExtraId))
            .Select(x => x.Price)
            .SumAsync(cancellationToken);
    }
    
    private async Task<decimal> CalculateRateRulesAsync(
        HallDto hall,
        CreateBookingCommand command,
        CancellationToken cancellationToken)
    {
        decimal price = 0;
        
        foreach (var rateRule in await dbContext.RateRules.ToListAsync(cancellationToken))
        {
            price += CalcRateRulePrice(hall, command, rateRule.StartTime, rateRule.EndTime, rateRule.Multiplier);    
        }

        return price;
    }
    
    private decimal CalcRateRulePrice(
        HallDto hall,
        CreateBookingCommand command,
        TimeOnly periodStart,
        TimeOnly periodEnd,
        decimal multiplier)
    {
        decimal minutes = (decimal)GetMinutes(command.StartTime, command.EndTime, periodStart, periodEnd);
        decimal pricePerMin = hall.HourPrice / 60;
        return minutes * pricePerMin * multiplier;
    }
    
    private double GetMinutes(TimeOnly startTime, TimeOnly endTime, TimeOnly billPeriodStart, TimeOnly billPeriodEnd)
    {
        var start = TimeOnlyExtensions.Max(startTime, billPeriodStart);
        var end = TimeOnlyExtensions.Min(endTime, billPeriodEnd);
        return start >= end ? 0 : (end - start).TotalMinutes;
    }
}