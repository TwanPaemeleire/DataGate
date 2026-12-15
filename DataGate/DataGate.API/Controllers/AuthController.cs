using DataGate.API.DTOs;
using DataGate.API.Models;
using DataGate.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DataGate.API.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<Organisation> _userManager;
    private readonly TokenService _tokenService;

    private const string _incorrectLoginMessage = "Invalid username or password.";
    private const string _lockedOutLoginMessage = "Your account is locked out. Please try again later.";
    private const string _duplicateUsernameMessage = "Username already exists.";

    public AuthController(UserManager<Organisation> userManager, TokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        Organisation org = new Organisation
        {
            UserName = request.UserName,
            Name = request.OrganisationName
        };

        var result = await _userManager.CreateAsync(org, request.Password);
        if(!result.Succeeded)
        {
            if(result.Errors.Any(e => e.Code == "DuplicateUserName"))
            {
                return Problem(detail: _duplicateUsernameMessage, statusCode: StatusCodes.Status409Conflict);
            }
            foreach (IdentityError error in result.Errors)
            {
                string key = error.Code.StartsWith("Password") ? nameof(RegisterRequest.Password) : string.Empty;
                ModelState.AddModelError(key, error.Description);
            }
            return ValidationProblem(ModelState);
        }

        RegisterResponse response = new RegisterResponse
        {
            OrganisationId = org.Id,
            OrganisationName = org.Name,
            UserName = org.UserName
        };
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var org = await _userManager.FindByNameAsync(request.UserName);
        if(org == null)
        {
            return Problem(detail: _incorrectLoginMessage, statusCode: StatusCodes.Status401Unauthorized);
        }
        if(await _userManager.IsLockedOutAsync(org))
        {
            return Problem(detail: _lockedOutLoginMessage, statusCode: StatusCodes.Status401Unauthorized);
        }
        if(!await _userManager.CheckPasswordAsync(org, request.Password))
        {
            await _userManager.AccessFailedAsync(org);
            return Problem(detail: _incorrectLoginMessage, statusCode: StatusCodes.Status401Unauthorized);
        }

        await _userManager.ResetAccessFailedCountAsync(org);
        string token = _tokenService.CreateToken(org);
        LoginResponse response = new LoginResponse
        {
            Token = token
        };
        return Ok(response);
    }
}
