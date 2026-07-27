using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MOR.Application.Interfaces;
using MOR.Application.Models.Commands.Booking;
using MOR.Application.Models.Responses;
using MOR.Domain;

namespace MOR.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly IBookingService bookingService;

    public BookingController(IBookingService bookingService)
    {
        this.bookingService = bookingService;
    }
    
    [HttpPost]
    [Authorize(Roles = DomainSettings.Roles.User)]
    public async Task<ActionResult<BookingResponse>> Create([FromBody] CreateBookingCommand command)
    {
        return Ok(await bookingService.CreateBookingAsync(UserId, command));
    }
    
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}