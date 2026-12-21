using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VanguardATS.Application.DTOs;
using VanguardATS.Domain.Entities;
using VanguardATS.Domain.Enums;
using VanguardATS.Infrastructure.Persistence;

namespace VanguardATS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ApplicationsController(AppDbContext db)
    {
        _db = db;
    }

    // Applicant only: Apply for a job
    [Authorize(Roles = "Applicant")]
    [HttpPost]
    public async Task<IActionResult> Apply(ApplyJobRequest request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var profile = await _db.ApplicantProfiles
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile is null)
            return BadRequest(new { message = "Applicant profile not found." });

        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == request.JobId && j.IsPublished && !j.IsDeleted);
        if (job is null)
            return NotFound(new { message = "Job not found or no longer open." });

        var alreadyApplied = await _db.JobApplications
            .AnyAsync(a => a.JobId == request.JobId && a.ApplicantProfileId == profile.Id && !a.IsDeleted);

        if (alreadyApplied)
            return BadRequest(new { message = "You have already applied for this job." });

        var application = new JobApplication
        {
            JobId = job.Id,
            ApplicantProfileId = profile.Id,
            CoverLetter = request.CoverLetter?.Trim(),
            Stage = ApplicationStage.Applied
        };

        _db.JobApplications.Add(application);
        await _db.SaveChangesAsync();

        return Ok(new ApplicationResponse(
            application.Id,
            job.Id,
            job.Title,
            profile.Id,
            profile.User.FullName,
            profile.User.Email,
            application.Stage.ToString(),
            application.CoverLetter,
            application.CreatedAtUtc
        ));
    }

    // Applicant only: View my applications
    [Authorize(Roles = "Applicant")]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyApplications()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var apps = await _db.JobApplications
            .Include(a => a.Job)
            .Include(a => a.ApplicantProfile)
                .ThenInclude(p => p.User)
            .Where(a => a.ApplicantProfile.UserId == userId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Select(a => new ApplicationResponse(
                a.Id,
                a.JobId,
                a.Job.Title,
                a.ApplicantProfileId,
                a.ApplicantProfile.User.FullName,
                a.ApplicantProfile.User.Email,
                a.Stage.ToString(),
                a.CoverLetter,
                a.CreatedAtUtc
            ))
            .ToListAsync();

        return Ok(apps);
    }

    // Employer only: View applications for a specific job
    [Authorize(Roles = "Employer")]
    [HttpGet("job/{jobId:guid}")]
    public async Task<IActionResult> GetApplicationsForJob(Guid jobId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var job = await _db.Jobs
            .Include(j => j.Company)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.Company.UserId == userId && !j.IsDeleted);

        if (job is null)
            return NotFound(new { message = "Job not found or you do not have access." });

        var apps = await _db.JobApplications
            .Include(a => a.ApplicantProfile)
                .ThenInclude(p => p.User)
            .Where(a => a.JobId == jobId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Select(a => new ApplicationResponse(
                a.Id,
                a.JobId,
                job.Title,
                a.ApplicantProfileId,
                a.ApplicantProfile.User.FullName,
                a.ApplicantProfile.User.Email,
                a.Stage.ToString(),
                a.CoverLetter,
                a.CreatedAtUtc
            ))
            .ToListAsync();

        return Ok(apps);
    }

    // Employer only: Update application stage
    [Authorize(Roles = "Employer")]
    [HttpPatch("{id:guid}/stage")]
    public async Task<IActionResult> UpdateStage(Guid id, UpdateApplicationStageRequest request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var application = await _db.JobApplications
            .Include(a => a.Job)
                .ThenInclude(j => j.Company)
            .FirstOrDefaultAsync(a => a.Id == id && a.Job.Company.UserId == userId && !a.IsDeleted);

        if (application is null)
            return NotFound(new { message = "Application not found or you do not have access." });

        application.Stage = request.Stage;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Application stage updated.", stage = application.Stage.ToString() });
    }
}