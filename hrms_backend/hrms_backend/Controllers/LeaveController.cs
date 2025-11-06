using hrms_backend.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hrms_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly AppDbContext _context;
        public LeaveController(AppDbContext context)
        {
            _context = context;
        }

        //[HttpGet]
        //public IActionResult GetAllLeaves()    
        //{
        //    var allLeaves = _context.leaves.ToList();
        //    return Ok(allLeaves);
        //}

        [HttpGet]
        public IActionResult GetAllLeaves()
        {
            var allLeaves = _context.leaves
                .Join(
                    _context.employees,
                    leave => leave.EmployeeId,
                    emp => emp.EmployeeId,
                    (leave, emp) => new
                    {
                        leave.LeaveId,
                        leave.EmployeeId,
                        EmployeeName = emp.Name, 
                        leave.Title,
                        leave.Reason,
                        leave.FromDate,
                        leave.ToDate,
                        leave.Status,
                        leave.Description
                    }
                )
                .ToList();

            return Ok(allLeaves);
        }


        [HttpGet("{id}")]
        public IActionResult GetLeaveById(int id)
        {
            var leave = _context.leaves.Find(id);
            if (leave == null)
            {
                return NotFound(new { message = "Leave record not found" });
            }
            return Ok(leave);
        }

        [HttpGet("employee/{employeeId}")]
        public IActionResult GetLeaveHistoryByEmployee(int employeeId)
        {
            // Check if employee exists
            var employeeExists = _context.employees.Any(e => e.EmployeeId == employeeId);
            if (!employeeExists)
            {
                return NotFound(new { message = "Employee not found" });
            }

            // Fetch all leaves for that employee
            var leaveHistory = _context.leaves
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.FromDate)
                .ToList();

            if (!leaveHistory.Any())
            {
                return Ok(new { message = "No leave history found for this employee." });
            }

            return Ok(leaveHistory);
        }

        [HttpPost]
        public IActionResult CreateLeave([FromBody] Models.Leave newLeave)
        {
            if (newLeave == null)
            {
                return BadRequest(new { message = "Invalid leave request data." });
            }

            // Force status to Pending regardless of user input
            newLeave.Status = "Pending";

            _context.leaves.Add(newLeave);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetLeaveById), new { id = newLeave.LeaveId }, newLeave);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateLeave(int id, [FromBody] Models.Leave updatedLeave)
        {
            var existingLeave = _context.leaves.Find(id);
            if (existingLeave == null)
            {
                return NotFound(new { message = "Leave record not found" });
            }
            // Update fields
            existingLeave.Title = updatedLeave.Title;
            existingLeave.FromDate = updatedLeave.FromDate;
            existingLeave.ToDate = updatedLeave.ToDate;
            existingLeave.Reason = updatedLeave.Reason;
            existingLeave.Description = updatedLeave.Description;
            //existingLeave.Status = updatedLeave.Status;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteLeave(int id)
        {
            var existingLeave = _context.leaves.Find(id);
            if (existingLeave == null)
            {
                return NotFound(new { message = "Leave record not found" });
            }
            _context.leaves.Remove(existingLeave);
            _context.SaveChanges();
            return NoContent();
        }

        // PUT — HR/Admin updates leave status only
        [HttpPut("{id}/status")]
        public IActionResult UpdateLeaveStatus(int id, [FromQuery] string newStatus, [FromQuery] int updaterId)
        {
            var leave = _context.leaves.Find(id);
            if (leave == null)
                return NotFound(new { message = "Leave record not found" });

            var updater = _context.employees.Find(updaterId);
            if (updater == null)
                return NotFound(new { message = "Updater (HR/Admin) not found" });

            if (!updater.IsAdmin)
                return Forbid("Only HR/Admin can update leave status.");

            var allowedStatuses = new[] { "Pending", "Accepted", "Rejected", "Cancelled" };
            if (!allowedStatuses.Contains(newStatus))
                return BadRequest(new { message = "Invalid status value." });

            leave.Status = newStatus;
            _context.SaveChanges();

            return Ok(new { message = $"Leave status updated to {newStatus} successfully." });
        }
    }
}
