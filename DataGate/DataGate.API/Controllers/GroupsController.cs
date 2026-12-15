using DataGate.API.Data;
using DataGate.API.DTOs;
using DataGate.API.Extensions;
using DataGate.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataGate.API.Controllers
{
    [Route("api/groups")]
    [ApiController]
    [Authorize]
    public class GroupsController : ControllerBase
    {
        private readonly DataGateDbContext _dbContext;

        private const string _groupNameAlreadyExistsMessage = "Group with this name already exists.";
        private const string _groupNotFoundMessage = "Group not found.";
        private const string _groupDeleteDataSubjectConflictMessage = "Cannot delete group with associated data subjects.";
        private const string _groupDeleteRetrievalRequestConflictMessage = "Cannot delete group with associated retrieval requests.";
        public GroupsController(DataGateDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            Group? group = await FindOwnGroup(id);
            if (group == null)
            {
                return Problem(detail: _groupNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
            }
            return Ok(ToResponse(group, await GetMembersCount(group.Id)));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Guid orgId = User.GetOrganisationId();
            var groups = await _dbContext.Groups
                .Where(g => g.OrganisationId == orgId)
                .OrderBy(g => g.Name)
                .Select(g => new GroupResponse
                {
                    CreatedAt = g.CreatedAt,
                    Id = g.Id,
                    Name = g.Name,
                    MembersCount = _dbContext.DataSubjects.Count(s => s.GroupId == g.Id)
                })
                .ToListAsync();
            return Ok(groups);
        }

        [HttpPost]
        public async Task<IActionResult> Create(GroupRequest request)
        {
            if(await FindOwnGroup(request.Name) != null)
            {
                return Problem(detail: _groupNameAlreadyExistsMessage, statusCode: StatusCodes.Status409Conflict);
            }
            Group group = new Group
            {
                Name = request.Name,
                OrganisationId = User.GetOrganisationId()
            };
            _dbContext.Groups.Add(group);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = group.Id }, ToResponse(group, 0));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, GroupRequest request)
        {
            Group? group = await FindOwnGroup(id);
            if (group == null)
            {
                return Problem(detail: _groupNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
            }
            Group? sameNameGroup = await FindOwnGroup(request.Name);
            if (sameNameGroup != null && sameNameGroup.Id != group.Id)
            {
                return Problem(detail: _groupNameAlreadyExistsMessage, statusCode: StatusCodes.Status409Conflict);
            }
            group.Name = request.Name;
            await _dbContext.SaveChangesAsync();
            return Ok(ToResponse(group, await GetMembersCount(group.Id)));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            Group? group = await FindOwnGroup(id);
            if (group == null)
            {
                return Problem(detail: _groupNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
            }
            if(await _dbContext.DataSubjects.AnyAsync(ds => ds.GroupId == group.Id))
            {
                return Problem(detail: _groupDeleteDataSubjectConflictMessage, statusCode: StatusCodes.Status409Conflict);
            }
            if(await _dbContext.RetrievalRequests.AnyAsync(rr => rr.GroupId == group.Id))
            {
                return Problem(detail: _groupDeleteRetrievalRequestConflictMessage, statusCode: StatusCodes.Status409Conflict);
            }
            _dbContext.Groups.Remove(group);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        private GroupResponse ToResponse(Group group, int membersCount)
        {
            return new GroupResponse
            {
                Id = group.Id,
                Name = group.Name,
                CreatedAt = group.CreatedAt,
                MembersCount = membersCount
            };
        }

        private async Task<int> GetMembersCount(Guid groupId)
        {
            return await _dbContext.DataSubjects.CountAsync(ds => ds.GroupId == groupId);
        }

        private async Task<Group?> FindOwnGroup(string groupName)
        {
            Guid orgId = User.GetOrganisationId();
            return await _dbContext.Groups.FirstOrDefaultAsync(g => g.OrganisationId == orgId && g.Name == groupName);
        }

        private async Task<Group?> FindOwnGroup(Guid groupId)
        {
            Guid orgId = User.GetOrganisationId();
            return await _dbContext.Groups.FirstOrDefaultAsync(g => g.OrganisationId == orgId && g.Id == groupId);
        }
    }
}
