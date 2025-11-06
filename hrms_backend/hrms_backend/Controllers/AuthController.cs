using hrms_backend.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace hrms_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Email and Password are required." });
            }

            // Find employee by email
            var employee = _context.employees.FirstOrDefault(e => e.Email == request.Email);

            if (employee == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // Compare plain password (you can add hashing later)
            if (employee.Password != request.Password)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // ✅ Login successful
            return Ok(new
            {
                message = "Login successful!",
                employee.EmployeeId,
                employee.Name,
                employee.Email,
                employee.Department,
                employee.IsAdmin
            });
        }

        // DTO class for login request
        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }
    }
}
