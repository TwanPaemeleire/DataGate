using DataGate.API.Data;
using DataGate.API.DTOs;
using DataGate.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataGate.API.Controllers;
[Route("api/organisations")]
[ApiController]
[Authorize]
public class OrganisationsController : ControllerBase
{
    private readonly UserManager<Organisation> _userManager;
    private readonly DataGateDbContext _dbContext;

    private const string _organisationNotFoundMessage = "Organisation not found.";

    public OrganisationsController(UserManager<Organisation> userManager, DataGateDbContext context)
    {
        _userManager = userManager;
        _dbContext = context;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetSelfOrganisationData()
    {
        var user = await _userManager.GetUserAsync(User);
        if(user == null)
        {
            return Problem(detail: _organisationNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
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

    [HttpGet]
    public async Task<IActionResult> GetAllOrganisations()
    {
        var organisations = await _dbContext.Users
            .OrderBy(o => o.Name)
            .Select(o => new OrganisationSummaryResponse
            {
                Id = o.Id,
                Name = o.Name
            })
            .ToListAsync();
        return Ok(organisations);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrganisationById(Guid id)
    {
        var organisation = await _dbContext.Users.FirstOrDefaultAsync(o => o.Id == id);
        if (organisation == null)
        {
            return Problem(detail: _organisationNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
        }
        var response = new OrganisationSummaryResponse
        {
            Id = organisation.Id,
            Name = organisation.Name
        };
        return Ok(response);
    }

    [HttpGet("{id}/groups")]
    public async Task<IActionResult> GetOrganisationGroups(Guid id)
    {
        if (!await _dbContext.Users.AnyAsync(o => o.Id == id))
        {
            return Problem(detail: _organisationNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
        }

        var groups = await _dbContext.Groups
            .Where(g => g.OrganisationId == id)
            .OrderBy(g => g.Name)
            .Select(g => new GroupSummaryResponse
            {
                Id = g.Id,
                Name = g.Name,
                MembersCount = _dbContext.DataSubjects.Count(s => s.GroupId == g.Id)
            })
            .ToListAsync();
        return Ok(groups);
    }
}