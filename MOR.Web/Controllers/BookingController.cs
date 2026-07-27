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

    /// <summary>
    /// Creates a new booking for a hall.
    ///
    /// The booking is created for the currently authenticated user.
    /// </summary>
    /// <param name="command">The data required to create a booking.</param>
    /// <returns>The created booking information.</returns>
    [HttpPost]
    [Authorize(Roles = DomainSettings.Roles.User)]
    public async Task<ActionResult<BookingResponse>> Create([FromBody] CreateBookingCommand command, CancellationToken cancellationToken)
    {
        return Ok(await bookingService.CreateBookingAsync(UserId, command, cancellationToken));
    }

    /// <summary>
    /// Gets the identifier of the currently authenticated user.
    /// </summary>
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}