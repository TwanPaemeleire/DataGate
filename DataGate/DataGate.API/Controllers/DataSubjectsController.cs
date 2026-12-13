using DataGate.API.Data;
using DataGate.API.DTOs;
using DataGate.API.Extensions;
using DataGate.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataGate.API.Controllers;
[Route("api/data-subjects")]
[ApiController]
[Authorize]
public class DataSubjectsController : ControllerBase
{
    private readonly DataGateDbContext _dbContext;

    private const string _dataSubjectNotFoundMessage = "Data subject not found.";
    private const string _dataSubjectDeleteConflictMessage = "Cannot delete data subject with associated retrieval request items.";
    private const string _dataSubjectGroupNotFoundMessage = "Trying to add/move a data subject to a group that could not be found.";
    public DataSubjectsController(DataGateDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var subject = await FindOwnDataSubject(id);
        if (subject == null)
        {
            return NotFound(_dataSubjectNotFoundMessage);
        }

        return Ok(ToResponse(subject));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        Guid orgId = User.GetOrganisationId();
        var subjects = await _dbContext.DataSubjects
            .Where(s => s.OrganisationId == orgId)
            .OrderBy(s => s.CreatedAt)
            .ToListAsync();
        return Ok(subjects.Select(ToResponse));
    }

    [HttpPost]
    public async Task<IActionResult> Create(DataSubjectRequest request)
    {
        if (!await IsOwnGroup(request.GroupId))
        {
            return BadRequest(_dataSubjectGroupNotFoundMessage);
        }
        DataSubject dataSubject = new DataSubject
        {
            Id = Guid.NewGuid(),
            OrganisationId = User.GetOrganisationId(),
            FullName = request.FullName,
            AdditionalInfo = request.AdditionalInfo,
            DateOfBirth = request.DateOfBirth,
            CreatedAt = DateTime.UtcNow,
            GroupId = request.GroupId
        };

        _dbContext.DataSubjects.Add(dataSubject);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dataSubject.Id }, ToResponse(dataSubject));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, DataSubjectRequest request)
    {
        var subject = await FindOwnDataSubject(id);
        if (subject == null)
        {
            return NotFound(_dataSubjectNotFoundMessage);
        }
        if(!await IsOwnGroup(request.GroupId))
        {
            return BadRequest(_dataSubjectGroupNotFoundMessage);
        }
        subject.FullName = request.FullName;
        subject.AdditionalInfo = request.AdditionalInfo;
        subject.DateOfBirth = request.DateOfBirth;
        subject.GroupId = request.GroupId;
        await _dbContext.SaveChangesAsync();
        return Ok(ToResponse(subject));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var subject = await FindOwnDataSubject(id);
        if (subject == null)
        {
            return NotFound(_dataSubjectNotFoundMessage);
        }
        if(await _dbContext.RetrievalRequestItems.AnyAsync(i => i.DataSubjectId == id))
        {
            return Conflict(_dataSubjectDeleteConflictMessage);
        }
        _dbContext.DataSubjects.Remove(subject);
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    private DataSubjectResponse ToResponse(DataSubject subject)
    {
        return new DataSubjectResponse
        {
            Id = subject.Id,
            FullName = subject.FullName,
            DateOfBirth = subject.DateOfBirth,
            AdditionalInfo = subject.AdditionalInfo,
            CreatedAt = subject.CreatedAt,
            GroupId = subject.GroupId
        };
    }


    private async Task<DataSubject?> FindOwnDataSubject(Guid id)
    {
        Guid orgId = User.GetOrganisationId();
        return await _dbContext.DataSubjects.FirstOrDefaultAsync(s => s.Id == id && s.OrganisationId == orgId);
    }

    private async Task<bool> IsOwnGroup(Guid groupId)
    {
        Guid orgId = User.GetOrganisationId();
        return await _dbContext.Groups.AnyAsync(g => g.Id == groupId && g.OrganisationId == orgId);
    }
}