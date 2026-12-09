using System.Security.Claims;
using Belus.DataAccess;
using InterviewAssignment4.Business.Rules;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace InterviewAssignment4.Server.Controllers.Api;

[Produces("application/json")]
[Route("api/v2/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly ILogger<AccountController> _logger;
    private readonly StorageService _storageService;

    public AccountController(ILogger<AccountController> logger, StorageService storageService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
    }

    [Route("SignIn")]
    [HttpPost]
    public async Task<IActionResult> SignInAsync(DataTransfer.Objects.SignInRequest request)
    {
        DataTransfer.Objects.User? user = await UserRules.VerifyCredentialsAsync(_storageService, request.UserName, request.Password);
        if (user is null)
        {
            _logger.LogWarning("Failed sign in attempt.");
            return Unauthorized();
        }

        ClaimsIdentity identity = new(
            [
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        _logger.LogInformation("User {UserId} signed in.", user.UserId);

        return Ok(user);
    }

    [Route("SignOut")]
    [HttpPost]
    public async Task<IActionResult> SignOutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    /// <summary>
    /// Returns the signed in user, or no content when nobody is signed in.
    /// </summary>
    [Route("Current")]
    [HttpGet]
    public async Task<IActionResult> GetCurrentAsync()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
        {
            return NoContent();
        }

        DataTransfer.Objects.User? user = await UserRules.GetByIdAsync(_storageService, userId);

        return user is null ? NoContent() : Ok(user);
    }
}
