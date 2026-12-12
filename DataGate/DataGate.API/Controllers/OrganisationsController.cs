using DataGate.API.DTOs;
using DataGate.API.Extensions;
using DataGate.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DataGate.API.Controllers;
[Route("api/organisations")]
[ApiController]
[Authorize]
public class OrganisationsController : ControllerBase
{
    private readonly UserManager<Organisation> _userManager;

    public OrganisationsController(UserManager<Organisation> userManager)
    {
        _userManager = userManager;
    }
    [HttpGet("me")]
    public async Task<IActionResult> GetSelfOrganisationData()
    {
        var user = await _userManager.GetUserAsync(User);
        if(user == null)
        {
            return NotFound("Organisation not found.");
        }
        var response = new OrganisationDataResponse
        {
            OrganisationId = user.Id,
            OrganisationName = user.Name,
            UserName = user.UserName!,
            CreatedAt = user.CreatedAt
        };
        return Ok(response);
    }
}