using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers.Api;

[Route("api/jobs")]
[ApiController]
public class JobsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public JobsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/jobs
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetJobs([FromQuery] string? category, [FromQuery] string? location, [FromQuery] string? status)
    {
        var query = _context.JobPostings
            .Include(j => j.EmployerUser)
            .AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(j => j.Category.ToLower() == category.ToLower());

        if (!string.IsNullOrEmpty(location))
            query = query.Where(j => j.Location.ToLower().Contains(location.ToLower()));

        if (!string.IsNullOrEmpty(status))
            query = query.Where(j => j.Status == status);

        var result = await query.Select(j => new
        {
            j.JobPostingId,
            j.Title,
            j.Category,
            j.Description,
            j.RequiredSkills,
            j.RequiredExperience,
            j.DailyRate,
            j.Location,
            j.Status,
            j.PostedDate,
            EmployerName = j.EmployerUser != null ? j.EmployerUser.Name : "Employer"
        }).ToListAsync();

        return Ok(result);
    }

    // GET: api/jobs/5
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetJob(int id)
    {
        var job = await _context.JobPostings
            .Include(j => j.EmployerUser)
            .FirstOrDefaultAsync(j => j.JobPostingId == id);

        if (job == null) return NotFound(new { message = "Job posting not found" });

        return Ok(new
        {
            job.JobPostingId,
            job.Title,
            job.Category,
            job.Description,
            job.RequiredSkills,
            job.RequiredExperience,
            job.DailyRate,
            job.Location,
            job.Status,
            job.PostedDate,
            EmployerName = job.EmployerUser?.Name
        });
    }

    // POST: api/jobs
    [HttpPost]
    public async Task<ActionResult<JobPosting>> PostJob([FromBody] JobPosting job)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        job.PostedDate = DateTime.Now;
        if (string.IsNullOrEmpty(job.Status)) job.Status = "Open";

        _context.JobPostings.Add(job);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetJob), new { id = job.JobPostingId }, job);
    }

    // PUT: api/jobs/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutJob(int id, [FromBody] JobPosting job)
    {
        if (id != job.JobPostingId) return BadRequest(new { message = "ID mismatch" });

        var existing = await _context.JobPostings.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Title = job.Title;
        existing.Category = job.Category;
        existing.Description = job.Description;
        existing.RequiredSkills = job.RequiredSkills;
        existing.RequiredExperience = job.RequiredExperience;
        existing.DailyRate = job.DailyRate;
        existing.Location = job.Location;
        existing.Status = job.Status;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/jobs/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var job = await _context.JobPostings.FindAsync(id);
        if (job == null) return NotFound();

        _context.JobPostings.Remove(job);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Job deleted successfully" });
    }
}
