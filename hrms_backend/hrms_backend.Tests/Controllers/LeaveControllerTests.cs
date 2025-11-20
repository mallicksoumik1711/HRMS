using hrms_backend.Controllers;

using hrms_backend.Data;

using hrms_backend.Models;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

namespace hrms_backend.tests.Controllers

{

    public class LeaveControllerTests

    {

        private readonly AppDbContext _context;

        private readonly LeaveController _controller;

        public LeaveControllerTests()

        {

            var options = new DbContextOptionsBuilder<AppDbContext>()

                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())

                .Options;

            _context = new AppDbContext(options);

            _context.Database.EnsureCreated();

            _controller = new LeaveController(_context);

        }

        // Helper Create a valid employee

        private Employee CreateEmployee(bool isAdmin = false)

        {

            return new Employee

            {

                Name = "John Doe",

                Email = Guid.NewGuid() + "@example.com",

                Phone = "9876543210",

                Department = "IT",

                Password = "Test@123",

                JoiningDate = DateOnly.FromDateTime(DateTime.UtcNow),

                EmploymentType = "Fulltime",

                ManagerId = null,

                IsAdmin = isAdmin,

                MyJuniors = new List<int>(),

                TotalLeaves = 30,

                LeavesTaken = 0,

                LeavesRemaining = 30

            };

        }

        // Helper Create valid leave

        private Leave CreateLeave(int employeeId)

        {

            return new Leave

            {

                EmployeeId = employeeId,

                Title = "Test Leave",

                Reason = "Personal",

                Description = "Testing leave",

                FromDate = DateOnly.FromDateTime(DateTime.UtcNow),

                ToDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),

                Status = "Pending"

            };

        }

        // GET ALL LEAVES 

        [Fact]

        public void GetAllLeaves_ReturnsJoinedData()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.GetAllLeaves();

            var ok = Assert.IsType<OkObjectResult>(result);

            var list = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

            Assert.Single(list);

        }

        // GET LEAVE BY ID

        [Fact]

        public void GetLeaveById_ReturnsLeave()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.GetLeaveById(leave.LeaveId);

            var ok = Assert.IsType<OkObjectResult>(result);

            var returned = Assert.IsType<Leave>(ok.Value);

            Assert.Equal(leave.LeaveId, returned.LeaveId);

        }

        [Fact]

        public void GetLeaveById_ReturnsNotFound()

        {

            var result = _controller.GetLeaveById(999);

            Assert.IsType<NotFoundObjectResult>(result);

        }

        // GET LEAVE HISTORY BY EMPLOYEE

        [Fact]

        public void GetLeaveHistoryByEmployee_ReturnsHistory()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.GetLeaveHistoryByEmployee(emp.EmployeeId);

            var ok = Assert.IsType<OkObjectResult>(result);

            var list = Assert.IsAssignableFrom<IEnumerable<Leave>>(ok.Value);

            Assert.Single(list);

        }

        [Fact]

        public void GetLeaveHistoryByEmployee_ReturnsNotFound_WhenEmployeeMissing()

        {

            var result = _controller.GetLeaveHistoryByEmployee(999);

            Assert.IsType<NotFoundObjectResult>(result);

        }

        [Fact]

        public void GetLeaveHistoryByEmployee_ReturnsMessage_WhenNoHistory()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var result = _controller.GetLeaveHistoryByEmployee(emp.EmployeeId);

            var ok = Assert.IsType<OkObjectResult>(result);

            var messageProp = ok.Value.GetType().GetProperty("message");

            var message = messageProp.GetValue(ok.Value)?.ToString();

            Assert.Equal("No leave history found for this employee.", message);

        }

        // CREATE LEAVE

        [Fact]

        public void CreateLeave_ReturnsCreated()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            var result = _controller.CreateLeave(leave);

            var created = Assert.IsType<CreatedAtActionResult>(result);

            var returned = Assert.IsType<Leave>(created.Value);

            Assert.Equal("Pending", returned.Status);

        }

        [Fact]

        public void CreateLeave_ReturnsBadRequest_WhenNull()

        {

            var result = _controller.CreateLeave(null);

            Assert.IsType<BadRequestObjectResult>(result);

        }

        // UPDATE LEAVE

        [Fact]

        public void UpdateLeave_ReturnsNoContent()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var updated = CreateLeave(emp.EmployeeId);

            var result = _controller.UpdateLeave(leave.LeaveId, updated);

            Assert.IsType<NoContentResult>(result);

        }

        [Fact]

        public void UpdateLeave_ReturnsNotFound()

        {

            var result = _controller.UpdateLeave(999, CreateLeave(1));

            Assert.IsType<NotFoundObjectResult>(result);

        }

        // DELETE LEAVE

        [Fact]

        public void DeleteLeave_ReturnsNoContent()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.DeleteLeave(leave.LeaveId);

            Assert.IsType<NoContentResult>(result);

        }

        [Fact]

        public void DeleteLeave_ReturnsNotFound()

        {

            var result = _controller.DeleteLeave(999);

            Assert.IsType<NotFoundObjectResult>(result);

        }

        // UPDATE LEAVE STATUS 

        [Fact]

        public void UpdateLeaveStatus_ReturnsOk_WhenAdminUpdates()

        {

            var admin = CreateEmployee(isAdmin: true);

            var emp = CreateEmployee();

            _context.employees.Add(admin);

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.UpdateLeaveStatus(

                leave.LeaveId, "Accepted", admin.EmployeeId);

            var ok = Assert.IsType<OkObjectResult>(result);

            Assert.Equal("Accepted", _context.leaves.Find(leave.LeaveId).Status);

        }

        [Fact]

        public void UpdateLeaveStatus_ReturnsNotFound_WhenLeaveMissing()

        {

            var admin = CreateEmployee(isAdmin: true);

            _context.employees.Add(admin);

            _context.SaveChanges();

            var result = _controller.UpdateLeaveStatus(999, "Accepted", admin.EmployeeId);

            Assert.IsType<NotFoundObjectResult>(result);

        }

        [Fact]

        public void UpdateLeaveStatus_ReturnsNotFound_WhenUpdaterMissing()

        {

            var emp = CreateEmployee();

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.UpdateLeaveStatus(leave.LeaveId, "Accepted", 999);

            Assert.IsType<NotFoundObjectResult>(result);

        }

        [Fact]

        public void UpdateLeaveStatus_ReturnsForbidden_WhenUpdaterNotAdmin()

        {

            var user = CreateEmployee(isAdmin: false);

            var emp = CreateEmployee();

            _context.employees.Add(user);

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.UpdateLeaveStatus(leave.LeaveId, "Accepted", user.EmployeeId);

            Assert.IsType<ForbidResult>(result);

        }

        [Fact]

        public void UpdateLeaveStatus_ReturnsBadRequest_WhenInvalidStatus()

        {

            var admin = CreateEmployee(isAdmin: true);

            var emp = CreateEmployee();

            _context.employees.Add(admin);

            _context.employees.Add(emp);

            _context.SaveChanges();

            var leave = CreateLeave(emp.EmployeeId);

            _context.leaves.Add(leave);

            _context.SaveChanges();

            var result = _controller.UpdateLeaveStatus(

                leave.LeaveId, "WRONG_STATUS", admin.EmployeeId);

            Assert.IsType<BadRequestObjectResult>(result);

        }

    }

}

