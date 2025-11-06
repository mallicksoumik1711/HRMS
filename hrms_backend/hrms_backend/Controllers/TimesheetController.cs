using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hrms_backend.Models;
using hrms_backend.Data;

namespace hrms_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimesheetController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TimesheetController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Timesheet
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Timesheet>>> GetTimesheets()
        {
            var timesheets = await _context.timesheets
                .Include(t => t.Employee)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.StartTime)
                .ToListAsync();

            return Ok(timesheets);
        }

        // GET: api/Timesheet/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Timesheet>> GetTimesheet(int id)
        {
            var timesheet = await _context.timesheets
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.TimesheetId == id);

            if (timesheet == null)
                return NotFound(new { message = $"Timesheet with ID {id} not found" });

            return Ok(timesheet);
        }

        // GET: api/Timesheet/employee/5
        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IEnumerable<Timesheet>>> GetTimesheetsByEmployee(int employeeId)
        {
            var timesheets = await _context.timesheets
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.StartTime)
                .ToListAsync();

            return Ok(timesheets);
        }

        // GET: api/Timesheet/date/2025-10-18
        [HttpGet("date/{date}")]
        public async Task<ActionResult<IEnumerable<Timesheet>>> GetTimesheetsByDate(string date)
        {
            var targetDate = DateOnly.Parse(date);
            var timesheets = await _context.timesheets
                .Where(t => t.Date == targetDate)
                .Include(t => t.Employee)
                .ToListAsync();

            return Ok(timesheets);
        }

        // POST: api/Timesheet
        [HttpPost]
        public async Task<ActionResult<Timesheet>> CreateTimesheet(Timesheet timesheet)
        {
            // Validate EmployeeId exists
            var employeeExists = await _context.employees.AnyAsync(e => e.EmployeeId == timesheet.EmployeeId);
            if (!employeeExists)
                return BadRequest(new { message = "Invalid EmployeeId. Employee does not exist." });

            _context.timesheets.Add(timesheet);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTimesheets), new { id = timesheet.TimesheetId }, timesheet);
        }

        // POST: api/Timesheet/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult> CreateTimesheets([FromBody] List<Timesheet> timesheets)
        {
            // Validate all EmployeeIds exist
            var employeeIds = timesheets.Select(t => t.EmployeeId).Distinct();
            var validEmployees = await _context.employees
                .Where(e => employeeIds.Contains(e.EmployeeId))
                .Select(e => e.EmployeeId)
                .ToListAsync();

            var invalidEmployeeIds = employeeIds.Except(validEmployees).ToList();
            if (invalidEmployeeIds.Any())
                return BadRequest(new { message = $"Invalid EmployeeIds: {string.Join(", ", invalidEmployeeIds)}" });

            _context.timesheets.AddRange(timesheets);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{timesheets.Count} timesheet entries created successfully" });
        }

        // PUT: api/Timesheet/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTimesheet(int id, Timesheet timesheet)
        {
            if (id != timesheet.TimesheetId)
                return BadRequest(new { message = "Timesheet ID mismatch" });

            var existing = await _context.timesheets.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Timesheet with ID {id} not found" });

            // Update all fields
            existing.EmployeeId = timesheet.EmployeeId;
            existing.Date = timesheet.Date;
            existing.Project = timesheet.Project;
            existing.TaskDetail = timesheet.TaskDetail;
            existing.HoursWorked = timesheet.HoursWorked;
            existing.StartTime = timesheet.StartTime;
            existing.EndTime = timesheet.EndTime;
            existing.Status = timesheet.Status;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Timesheet updated successfully" });
        }

        // DELETE: api/Timesheet/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTimesheet(int id)
        {
            var timesheet = await _context.timesheets.FindAsync(id);
            if (timesheet == null)
                return NotFound(new { message = $"Timesheet with ID {id} not found" });

            _context.timesheets.Remove(timesheet);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Timesheet deleted successfully" });
        }
    }
}