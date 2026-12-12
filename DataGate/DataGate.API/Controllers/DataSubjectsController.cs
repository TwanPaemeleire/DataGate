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
    public DataSubjectsController(DataGateDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        Guid orgId = User.GetOrganisationId();
        var subject = await FindOwnDataSubject(id, orgId);
        if (subject == null)
        {
            return NotFound("Data subject not found.");
        }

        return Ok(ToResponse(subject));
    }

    [HttpPost]
    public async Task<IActionResult> Create(DataSubjectRequest request)
    {
        DataSubject dataSubject = new DataSubject
        {
            Id = Guid.NewGuid(),
            OrganisationId = User.GetOrganisationId(),
            FullName = request.FullName,
            AdditionalInfo = request.AdditionalInfo,
            DateOfBirth = request.DateOfBirth,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.DataSubjects.Add(dataSubject);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dataSubject.Id }, ToResponse(dataSubject));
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

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, DataSubjectRequest request)
    {
        Guid orgId = User.GetOrganisationId();
        var subject = await FindOwnDataSubject(id, orgId);
        if (subject == null)
        {
            return NotFound("Data subject not found.");
        }
        subject.FullName = request.FullName;
        subject.AdditionalInfo = request.AdditionalInfo;
        subject.DateOfBirth = request.DateOfBirth;
        await _dbContext.SaveChangesAsync();
        return Ok(ToResponse(subject));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        Guid orgId = User.GetOrganisationId();
        var subject = await FindOwnDataSubject(id, orgId);
        if (subject == null)
        {
            return NotFound("Data subject not found.");
        }
        if(await _dbContext.RetrievalRequestItems.AnyAsync(i => i.DataSubjectId == id))
        {
            return Conflict("Cannot delete data subject with associated retrieval request items.");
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
        };
    }


    private async Task<DataSubject?> FindOwnDataSubject(Guid id, Guid orgId)
    {
        return await _dbContext.DataSubjects.FirstOrDefaultAsync(s => s.Id == id && s.OrganisationId == orgId);
    }
}