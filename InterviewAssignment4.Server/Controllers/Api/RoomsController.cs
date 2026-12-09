using Belus.DataAccess;
using InterviewAssignment4.Business.Rules;
using Microsoft.AspNetCore.Mvc;

namespace InterviewAssignment4.Server.Controllers.Api;

[Produces("application/json")]
[Route("api/v2/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly ILogger<RoomsController> _logger;
    private readonly StorageService _storageService;

    public RoomsController(ILogger<RoomsController> logger, StorageService storageService)
    {
        _logger = logger ?? throw new ArgumentException(nameof(logger));
        _storageService = storageService ?? throw new ArgumentException(nameof(storageService));
    }

    [Route("GetAll")]
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        try
        {
            IEnumerable<DataTransfer.Objects.Room> rooms = await RoomRules.GetAllAsync(_storageService);
            return Ok(rooms);
        }
        catch (ArgumentException ae)
        {
            return BadRequest(ae.Message);
        }
        catch (Exception e)
        {
            _logger.LogError(e, e.Message);
            throw;
        }
    }
}
