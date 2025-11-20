using hrms_backend.Controllers;
using hrms_backend.Data;
using hrms_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hrms_backend.tests.Controllers
{
    public class EmployeeControllerTests
    {
        private readonly AppDbContext _context;
        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _controller = new EmployeeController(_context);
        }

        // Helper to create a valid employee
        private Employee CreateValidEmployee()
        {
            return new Employee
            {
                Name = "John Doe",
                Email = "john@example.com",
                Phone = "9876543210",
                Department = "IT",
                Password = "Test@123",
                JoiningDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EmploymentType = "Fulltime",
                ManagerId = null,
                MyJuniors = new List<int>(),
                IsAdmin = false,
                TotalLeaves = 60,
                LeavesTaken = 0,
                LeavesRemaining = 60,
                Leaves = new List<Leave>(),
                Timesheets = new List<Timesheet>()
            };
        }

        // GET ALL EMPLOYEES
        [Fact]
        public void GetAllEmployees_ReturnsAll()
        {
            var emp1 = CreateValidEmployee();
            var emp2 = CreateValidEmployee();

            _context.employees.Add(emp1);
            _context.employees.Add(emp2);
            _context.SaveChanges();

            var result = _controller.GetAllEmployees();

            var ok = Assert.IsType<OkObjectResult>(result);
            var list = Assert.IsAssignableFrom<IEnumerable<Employee>>(ok.Value);

            Assert.Equal(2, list.Count());
        }

        // GET EMPLOYEE BY ID
        [Fact]
        public void GetEmployeeById_ReturnsEmployee()
        {
            var emp = CreateValidEmployee();
            _context.employees.Add(emp);
            _context.SaveChanges();

            var result = _controller.GetEmployeeById(emp.EmployeeId);

            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<Employee>(ok.Value);

            Assert.Equal(emp.EmployeeId, returned.EmployeeId);
        }

        [Fact]
        public void GetEmployeeById_ReturnsNotFound()
        {
            var result = _controller.GetEmployeeById(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // CREATE EMPLOYEE
        [Fact]
        public void CreateEmployee_ReturnsCreated_WhenValid()
        {
            var newEmp = CreateValidEmployee();

            var result = _controller.CreateEmployee(newEmp);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var returned = Assert.IsType<Employee>(created.Value);

            Assert.Equal(newEmp.Email, returned.Email);
        }

        [Fact]
        public void CreateEmployee_ReturnsBadRequest_WhenInvalidType()
        {
            var newEmp = CreateValidEmployee();
            newEmp.EmploymentType = "InvalidType";

            var result = _controller.CreateEmployee(newEmp);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // UPDATE EMPLOYEE
        [Fact]
        public void UpdateEmployee_ReturnsNotFound()
        {
            var update = CreateValidEmployee();

            var result = _controller.UpdateEmployee(999, update);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void UpdateEmployee_ReturnsBadRequest_WhenInvalidType()
        {
            var emp = CreateValidEmployee();
            _context.employees.Add(emp);
            _context.SaveChanges();

            var update = CreateValidEmployee();
            update.EmploymentType = "BadType";

            var result = _controller.UpdateEmployee(emp.EmployeeId, update);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void UpdateEmployee_ReturnsNoContent_WhenValid()
        {
            var emp = CreateValidEmployee();
            _context.employees.Add(emp);
            _context.SaveChanges();

            var update = CreateValidEmployee();

            var result = _controller.UpdateEmployee(emp.EmployeeId, update);

            Assert.IsType<NoContentResult>(result);
        }

        // DELETE EMPLOYEE
        [Fact]
        public void DeleteEmployee_ReturnsNoContent()
        {
            var emp = CreateValidEmployee();
            _context.employees.Add(emp);
            _context.SaveChanges();

            var result = _controller.DeleteEmployee(emp.EmployeeId);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void DeleteEmployee_ReturnsNotFound()
        {
            var result = _controller.DeleteEmployee(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // GET JUNIORS BY MANAGER
        [Fact]
        public void GetJuniorsByManagerId_ReturnsJuniors()
        {
            var manager = CreateValidEmployee();
            _context.employees.Add(manager);
            _context.SaveChanges();

            var junior = CreateValidEmployee();
            junior.ManagerId = manager.EmployeeId;
            _context.employees.Add(junior);
            _context.SaveChanges();

            var result = _controller.GetJuniorsByManagerId(manager.EmployeeId);

            var ok = Assert.IsType<OkObjectResult>(result);
            var list = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

            Assert.Single(list);
        }

        [Fact]
        public void GetJuniorsByManagerId_ReturnsNotFound_WhenManagerMissing()
        {
            var result = _controller.GetJuniorsByManagerId(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void GetJuniorsByManagerId_ReturnsMessage_WhenNoJuniors()
        {
            var manager = CreateValidEmployee();
            _context.employees.Add(manager);
            _context.SaveChanges();

            var result = _controller.GetJuniorsByManagerId(manager.EmployeeId);

            var ok = Assert.IsType<OkObjectResult>(result);

            var value = ok.Value;
            var messageProp = value.GetType().GetProperty("message");
            var message = messageProp.GetValue(value)?.ToString();

            Assert.Equal("No juniors assigned.", message);
        }
    }
}
