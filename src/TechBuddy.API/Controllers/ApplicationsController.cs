using Microsoft.AspNetCore.Mvc;
using TechBuddy.Application.DTOs;
using TechBuddy.Core.Interfaces;

namespace TechBuddy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ApplicationsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ApplicationDto>>> GetAllApplications()
    {
        var applications = await _unitOfWork.Applications.GetAllAsync();
        var applicationDtos = applications.Select(a => new ApplicationDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            Version = a.Version,
            Category = a.Category,
            IconUrl = a.IconUrl,
            Publisher = a.Publisher,
            IsPopular = a.IsPopular,
            RequiresApproval = a.RequiresApproval
        });

        return Ok(applicationDtos);
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<IEnumerable<ApplicationDto>>> GetByCategory(string category)
    {
        var applications = await _unitOfWork.Applications.GetByCategoryAsync(category);
        var applicationDtos = applications.Select(a => new ApplicationDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            Category = a.Category,
            IconUrl = a.IconUrl,
            Publisher = a.Publisher
        });

        return Ok(applicationDtos);
    }

    [HttpGet("persona/{persona}")]
    public async Task<ActionResult<IEnumerable<ApplicationDto>>> GetByPersona(string persona)
    {
        var applications = await _unitOfWork.Applications.GetByPersonaAsync(persona);
        var applicationDtos = applications.Select(a => new ApplicationDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            Category = a.Category,
            IconUrl = a.IconUrl,
            Publisher = a.Publisher
        });

        return Ok(applicationDtos);
    }

    [HttpGet("popular")]
    public async Task<ActionResult<IEnumerable<ApplicationDto>>> GetPopular()
    {
        var applications = await _unitOfWork.Applications.GetPopularApplicationsAsync();
        var applicationDtos = applications.Select(a => new ApplicationDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            Category = a.Category,
            IconUrl = a.IconUrl,
            Publisher = a.Publisher
        });

        return Ok(applicationDtos);
    }
}
