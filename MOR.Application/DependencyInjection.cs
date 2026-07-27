using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MOR.Application.Filters.Halls;
using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Interfaces;
using MOR.Application.Services;

namespace MOR.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IHallFilter, HallCapacityFilter>();
        services.AddScoped<IHallFilter, HallPageFilter>();
        services.AddScoped<IHallFilter, HallDateTimeRangeFilter>();
        services.AddScoped<IHallFilter, HallExtrasFilter>();

        services.AddScoped<IHallService, HallService>();
        services.AddScoped<IExtraService, ExtraService>();
        services.AddScoped<IHallExtraSynchronizer, HallExtraSynchronizer>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IReportService, ReportService>();
        
        return services;
    }
}