using hrms_backend.Data;
using hrms_backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hrms_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployee = _context.employees.ToList();
            return Ok(allEmployee);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _context.employees.Find(id);
            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }
            return Ok(employee);
        }

        // get juniors employees from manager id
        [HttpGet("manager/{managerId}/juniors")]
        public IActionResult GetJuniorsByManagerId(int managerId)
        {
            // Check if manager exists
            var manager = _context.employees.Find(managerId);
            if (manager == null)
            {
                return NotFound(new { message = "Manager not found" });
            }

            // Fetch juniors whose ManagerId = managerId
            var juniors = _context.employees
                .Where(e => e.ManagerId == managerId)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.Name,
                    e.Email,
                    e.Department,
                    e.IsAdmin
                })
                .ToList();

            if (!juniors.Any())
            {
                return Ok(new { message = "No juniors assigned." });
            }

            return Ok(juniors);
        }

        //[HttpPost]
        //public IActionResult CreateEmployee([FromBody] Models.Employee newEmployee)
        //{
        //    _context.employees.Add(newEmployee);
        //    _context.SaveChanges();
        //    return CreatedAtAction(nameof(GetEmployeeById), new { id = newEmployee.EmployeeId }, newEmployee);
        //}

        [HttpPost]
        public IActionResult CreateEmployee([FromBody] Employee newEmployee)
        {
            if (newEmployee == null)
                return BadRequest(new { message = "Invalid employee data." });

            // ✅ Validate EmploymentType
            var allowedTypes = new[] { "Fulltime", "Parttime", "Contract", "Internship" };
            if (!allowedTypes.Contains(newEmployee.EmploymentType))
            {
                return BadRequest(new
                {
                    message = "Invalid EmploymentType. Allowed values: Fulltime, Parttime, Contract, Internship."
                });
            }

            // ✅ Auto-set total leaves (HR doesn't send this)
            newEmployee.TotalLeaves = 60;

            _context.employees.Add(newEmployee);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetEmployeeById), new { id = newEmployee.EmployeeId }, newEmployee);
        }

        //[HttpPut("{id}")]
        //public IActionResult UpdateEmployee(int id, [FromBody] Models.Employee updatedEmployee)
        //{
        //    var existingEmployee = _context.employees.Find(id);
        //    if (existingEmployee == null)
        //    {
        //        return NotFound(new { message = "Employee not found" });
        //    }
        //    // Update fields
        //    existingEmployee.Name = updatedEmployee.Name;
        //    existingEmployee.Email = updatedEmployee.Email;
        //    existingEmployee.Department = updatedEmployee.Department;
        //    existingEmployee.Password = updatedEmployee.Password;
        //    existingEmployee.ManagerId = updatedEmployee.ManagerId;
        //    existingEmployee.MyJuniors = updatedEmployee.MyJuniors;
        //    existingEmployee.IsAdmin = updatedEmployee.IsAdmin;
        //    _context.SaveChanges();
        //    return NoContent();
        //}

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee updatedEmployee)
        {
            var existingEmployee = _context.employees.Find(id);
            if (existingEmployee == null)
                return NotFound(new { message = "Employee not found" });

            // ✅ Validate EmploymentType before updating
            var allowedTypes = new[] { "Fulltime", "Parttime", "Contract", "Internship" };
            if (!allowedTypes.Contains(updatedEmployee.EmploymentType))
            {
                return BadRequest(new
                {
                    message = "Invalid EmploymentType. Allowed values: Fulltime, Parttime, Contract, Internship."
                });
            }

            existingEmployee.Name = updatedEmployee.Name;
            existingEmployee.Email = updatedEmployee.Email;
            existingEmployee.Phone = updatedEmployee.Phone;
            existingEmployee.Department = updatedEmployee.Department;
            existingEmployee.Password = updatedEmployee.Password;
            existingEmployee.ManagerId = updatedEmployee.ManagerId;
            existingEmployee.MyJuniors = updatedEmployee.MyJuniors;
            existingEmployee.IsAdmin = updatedEmployee.IsAdmin;
            existingEmployee.EmploymentType = updatedEmployee.EmploymentType;
            existingEmployee.JoiningDate = updatedEmployee.JoiningDate;

            // Don’t touch TotalLeaves
            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _context.employees.Find(id);
            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }
            _context.employees.Remove(employee);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
