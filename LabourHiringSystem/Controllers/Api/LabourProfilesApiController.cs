using LabourHiringSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers.Api;

[Route("api/labourprofiles")]
[ApiController]
public class LabourProfilesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LabourProfilesApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/labourprofiles
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetProfiles([FromQuery] string? skill, [FromQuery] string? city)
    {
        var query = _context.LabourProfiles
            .Include(lp => lp.User)
            .AsQueryable();

        if (!string.IsNullOrEmpty(skill))
            query = query.Where(lp => lp.Skills.ToLower().Contains(skill.ToLower()));

        if (!string.IsNullOrEmpty(city))
            query = query.Where(lp => lp.City.ToLower().Contains(city.ToLower()));

        var result = await query.Select(lp => new
        {
            lp.LabourProfileId,
            lp.UserId,
            WorkerName = lp.User != null ? lp.User.Name : "",
            lp.Skills,
            lp.ExperienceYears,
            lp.ExpectedDailyWage,
            lp.City,
            lp.Phone,
            lp.AvailabilityStatus,
            lp.Bio,
            lp.UpdatedAt
        }).ToListAsync();

        return Ok(result);
    }
}
