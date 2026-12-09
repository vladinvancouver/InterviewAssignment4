using System.Security.Claims;
using Belus.DataAccess;
using InterviewAssignment4.Business.Rules;
using InterviewAssignment4.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterviewAssignment4.Server.Controllers.Api;

[Authorize]
[Produces("application/json")]
[Route("api/v2/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly ILogger<BookingsController> _logger;
    private readonly StorageService _storageService;

    public BookingsController(ILogger<BookingsController> logger, StorageService storageService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
    }

    [Route("GetUpcoming")]
    [HttpGet]
    public async Task<IActionResult> GetUpcomingAsync()
    {
        return Ok(await BookingRules.GetUpcomingAsync(_storageService));
    }

    [Route("GetMine")]
    [HttpGet]
    public async Task<IActionResult> GetMineAsync()
    {
        return Ok(await BookingRules.GetUpcomingByUserIdAsync(_storageService, GetUserId()));
    }

    [Route("Add")]
    [HttpPost]
    public async Task<IActionResult> AddAsync(DataTransfer.Objects.CreateBookingRequest request)
    {
        int userId = GetUserId();

        try
        {
            DataTransfer.Objects.Booking booking = await BookingRules.AddAsync(_storageService, userId, request);
            _logger.LogInformation("User {UserId} booked room {RoomId}.", userId, booking.RoomId);
            return Ok(booking);
        }
        catch (ArgumentException ae)
        {
            return BadRequest(new { message = ae.Message });
        }
        catch (BookingConflictException bce)
        {
            return Conflict(new { message = bce.Message });
        }
    }

    [Route("Update/{bookingId:int}")]
    [HttpPut]
    public async Task<IActionResult> UpdateAsync(int bookingId, DataTransfer.Objects.CreateBookingRequest request)
    {
        int userId = GetUserId();

        try
        {
            DataTransfer.Objects.Booking? booking = await BookingRules.UpdateAsync(_storageService, userId, bookingId, request);
            if (booking is null)
            {
                return NotFound();
            }

            _logger.LogInformation("User {UserId} updated booking {BookingId}.", userId, bookingId);
            return Ok(booking);
        }
        catch (ArgumentException ae)
        {
            return BadRequest(new { message = ae.Message });
        }
        catch (BookingConflictException bce)
        {
            return Conflict(new { message = bce.Message });
        }
    }

    [Route("Delete/{bookingId:int}")]
    [HttpDelete]
    public async Task<IActionResult> DeleteAsync(int bookingId)
    {
        int userId = GetUserId();

        if (!await BookingRules.DeleteAsync(_storageService, userId, bookingId))
        {
            return NotFound();
        }

        _logger.LogInformation("User {UserId} deleted booking {BookingId}.", userId, bookingId);
        return NoContent();
    }

    //The user always comes from the sign in cookie, never from the request.
    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
