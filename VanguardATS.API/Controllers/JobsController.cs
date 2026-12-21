using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VanguardATS.Application.DTOs;
using VanguardATS.Domain.Entities;
using VanguardATS.Infrastructure.Persistence;

namespace VanguardATS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _db;

    public JobsController(AppDbContext db)
    {
        _db = db;
    }

    // Public: Search & list published jobs
    [HttpGet]
    public async Task<IActionResult> GetJobs([FromQuery] string? search, [FromQuery] string? location)
    {
        var query = _db.Jobs
            .Include(j => j.Company)
            .Where(j => j.IsPublished && !j.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(j =>
                j.Title.ToLower().Contains(term) ||
                j.Description.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            var loc = location.Trim().ToLower();
            query = query.Where(j => j.Location.ToLower().Contains(loc));
        }

        var jobs = await query
            .OrderByDescending(j => j.CreatedAtUtc)
            .Select(j => new JobResponse(
                j.Id,
                j.CompanyId,
                j.Company.Name,
                j.Title,
                j.Description,
                j.Location,
                j.MinSalary,
                j.MaxSalary,
                j.JobType.ToString(),
                j.WorkMode.ToString(),
                j.DeadlineUtc,
                j.CreatedAtUtc
            ))
            .ToListAsync();

        return Ok(jobs);
    }

    // Public: Get single job by ID
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetJobById(Guid id)
    {
        var job = await _db.Jobs
            .Include(j => j.Company)
            .FirstOrDefaultAsync(j => j.Id == id && j.IsPublished && !j.IsDeleted);

        if (job is null)
            return NotFound(new { message = "Job not found." });

        return Ok(new JobResponse(
            job.Id,
            job.CompanyId,
            job.Company.Name,
            job.Title,
            job.Description,
            job.Location,
            job.MinSalary,
            job.MaxSalary,
            job.JobType.ToString(),
            job.WorkMode.ToString(),
            job.DeadlineUtc,
            job.CreatedAtUtc
        ));
    }

    // Employer only: Create a new job
    [Authorize(Roles = "Employer")]
    [HttpPost]
    public async Task<IActionResult> CreateJob(CreateJobRequest request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
        if (company is null)
            return BadRequest(new { message = "Company profile not found for this employer." });

        var job = new Job
        {
            CompanyId = company.Id,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Location = request.Location.Trim(),
            MinSalary = request.MinSalary,
            MaxSalary = request.MaxSalary,
            JobType = request.JobType,
            WorkMode = request.WorkMode,
            DeadlineUtc = request.DeadlineUtc,
            IsPublished = true
        };

        _db.Jobs.Add(job);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetJobById), new { id = job.Id }, new JobResponse(
            job.Id,
            job.CompanyId,
            company.Name,
            job.Title,
            job.Description,
            job.Location,
            job.MinSalary,
            job.MaxSalary,
            job.JobType.ToString(),
            job.WorkMode.ToString(),
            job.DeadlineUtc,
            job.CreatedAtUtc
        ));
    }
}