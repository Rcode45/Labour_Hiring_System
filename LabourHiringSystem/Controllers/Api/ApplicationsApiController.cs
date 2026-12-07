using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers.Api;

[Route("api/applications")]
[ApiController]
public class ApplicationsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ApplicationsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/applications
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetApplications([FromQuery] int? jobId, [FromQuery] int? labourId)
    {
        var query = _context.JobApplications
            .Include(a => a.JobPosting)
            .Include(a => a.LabourUser)
            .AsQueryable();

        if (jobId.HasValue) query = query.Where(a => a.JobPostingId == jobId.Value);
        if (labourId.HasValue) query = query.Where(a => a.LabourId == labourId.Value);

        var result = await query.Select(a => new
        {
            a.JobApplicationId,
            a.JobPostingId,
            JobTitle = a.JobPosting != null ? a.JobPosting.Title : "",
            a.LabourId,
            ApplicantName = a.LabourUser != null ? a.LabourUser.Name : "",
            a.ApplicationDate,
            a.ExpectedDailyWage,
            a.CoverNote,
            a.Status,
            a.EmployerComments
        }).ToListAsync();

        return Ok(result);
    }

    // POST: api/applications
    [HttpPost]
    public async Task<ActionResult<JobApplication>> SubmitApplication([FromBody] JobApplication app)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var existing = await _context.JobApplications
            .FirstOrDefaultAsync(a => a.JobPostingId == app.JobPostingId && a.LabourId == app.LabourId);

        if (existing != null)
        {
            return BadRequest(new { message = "Application already exists for this job" });
        }

        app.ApplicationDate = DateTime.Now;
        if (string.IsNullOrEmpty(app.Status)) app.Status = "Pending";

        _context.JobApplications.Add(app);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetApplications), new { id = app.JobApplicationId }, app);
    }

    // PUT: api/applications/5/status
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] ApplicationStatusDto dto)
    {
        var app = await _context.JobApplications.FindAsync(id);
        if (app == null) return NotFound();

        app.Status = dto.Status;
        if (!string.IsNullOrEmpty(dto.Comments)) app.EmployerComments = dto.Comments;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Status updated successfully", status = app.Status });
    }
}

public class ApplicationStatusDto
{
    public string Status { get; set; } = "Pending";
    public string? Comments { get; set; }
}
