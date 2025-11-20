using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using hrms_backend.Controllers;
using hrms_backend.Data;
using hrms_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace hrms_backend.tests.Controllers
{
    public class TimesheetControllerTests
    {
        private AppDbContext _context;
        private TimesheetController _controller;

        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        private void Init()
        {
            _context = GetDbContext();
            _controller = new TimesheetController(_context);
        }

        // Helper method to create a valid Employee
        private Employee CreateValidEmployee(int id = 1)
        {
            return new Employee
            {
                EmployeeId = id,
                Name = $"Test User {id}",
                Email = $"user{id}@example.com",
                Phone = "9999999999",
                Department = "IT",
                Password = "pass123",
                JoiningDate = DateOnly.FromDateTime(DateTime.Now),
                EmploymentType = "Fulltime",
                ManagerId = null,
                MyJuniors = new List<int>(),
                IsAdmin = false
            };
        }

        private Timesheet CreateValidTimesheet(int employeeId, int id = 1)
        {
            return new Timesheet
            {
                TimesheetId = id,
                EmployeeId = employeeId,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Project = "HRMS",
                TaskDetail = "Development Work",
                HoursWorked = 8,
                StartTime = "09:00",
                EndTime = "17:00",
                Status = "Pending"
            };
        }

        // GET All Timesheets
        [Fact]
        public async Task GetTimesheets_ReturnsOk()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(1));

            _context.timesheets.Add(CreateValidTimesheet(1, 1));
            _context.timesheets.Add(CreateValidTimesheet(1, 2));
            await _context.SaveChangesAsync();

            var result = await _controller.GetTimesheets();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsType<List<Timesheet>>(ok.Value);

            Assert.Equal(2, list.Count);
        }

        // GET Timesheet by ID
        [Fact]
        public async Task GetTimesheet_ReturnsNotFound_WhenMissing()
        {
            Init();
            var result = await _controller.GetTimesheet(999);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetTimesheet_ReturnsOk_WhenExists()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(1));
            var t = CreateValidTimesheet(1, 10);

            _context.timesheets.Add(t);
            await _context.SaveChangesAsync();

            var result = await _controller.GetTimesheet(10);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var ts = Assert.IsType<Timesheet>(ok.Value);

            Assert.Equal(10, ts.TimesheetId);
        }

        // GET Timesheets by Employee
        [Fact]
        public async Task GetTimesheetsByEmployee_ReturnsCorrectData()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(2));

            _context.timesheets.Add(CreateValidTimesheet(2, 1));
            _context.timesheets.Add(CreateValidTimesheet(2, 2));

            await _context.SaveChangesAsync();

            var result = await _controller.GetTimesheetsByEmployee(2);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsType<List<Timesheet>>(ok.Value);

            Assert.Equal(2, list.Count);
        }

        // GET Timesheets by Date
        [Fact]
        public async Task GetTimesheetsByDate_ReturnsCorrectData()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(3));

            var date = DateOnly.FromDateTime(DateTime.Today);

            _context.timesheets.Add(new Timesheet
            {
                TimesheetId = 20,
                EmployeeId = 3,
                Date = date,
                Project = "Test",
                TaskDetail = "Test Work",
                HoursWorked = 5,
                StartTime = "10:00",
                EndTime = "15:00",
                Status = "Pending"
            });

            await _context.SaveChangesAsync();

            var result = await _controller.GetTimesheetsByDate(date.ToString("yyyy-MM-dd"));

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsType<List<Timesheet>>(ok.Value);

            Assert.Single(list);
        }

        // POST CreateTimesheet
        [Fact]
        public async Task CreateTimesheet_ReturnsBadRequest_WhenEmployeeInvalid()
        {
            Init();

            var ts = CreateValidTimesheet(employeeId: 999, id: 1); 

            var result = await _controller.CreateTimesheet(ts);

            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateTimesheet_ReturnsCreated_WhenValid()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(1));
            await _context.SaveChangesAsync();

            var ts = CreateValidTimesheet(1, 1);

            var result = await _controller.CreateTimesheet(ts);

            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        // POST Bulk Create
        [Fact]
        public async Task CreateTimesheetsBulk_ReturnsBadRequest_WhenInvalidEmployee()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(10));
            await _context.SaveChangesAsync();

            var list = new List<Timesheet>
            {
                CreateValidTimesheet(10, 1),
                CreateValidTimesheet(999, 2)
            };

            var result = await _controller.CreateTimesheets(list);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateTimesheetsBulk_ReturnsOk_WhenValid()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(10));
            await _context.SaveChangesAsync();

            var list = new List<Timesheet>
            {
                CreateValidTimesheet(10, 1),
                CreateValidTimesheet(10, 2)
            };

            var result = await _controller.CreateTimesheets(list);

            Assert.IsType<OkObjectResult>(result);
        }

        // PUT Update
        [Fact]
        public async Task UpdateTimesheet_ReturnsBadRequest_WhenIdMismatch()
        {
            Init();
            var ts = CreateValidTimesheet(1, 1);

            var result = await _controller.UpdateTimesheet(99, ts);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateTimesheet_ReturnsNotFound_WhenMissing()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(1));
            await _context.SaveChangesAsync();

            var ts = CreateValidTimesheet(1, 1);

            var result = await _controller.UpdateTimesheet(1, ts);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task UpdateTimesheet_ReturnsOk_WhenValid()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(1));

            var ts = CreateValidTimesheet(1, 1);
            _context.timesheets.Add(ts);
            await _context.SaveChangesAsync();

            ts.Project = "Updated Project";

            var result = await _controller.UpdateTimesheet(1, ts);

            Assert.IsType<OkObjectResult>(result);
        }

        // DELETE
        [Fact]
        public async Task DeleteTimesheet_ReturnsNotFound_WhenMissing()
        {
            Init();

            var result = await _controller.DeleteTimesheet(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteTimesheet_ReturnsOk_WhenExists()
        {
            Init();
            _context.employees.Add(CreateValidEmployee(1));

            var ts = CreateValidTimesheet(1, 1);
            _context.timesheets.Add(ts);
            await _context.SaveChangesAsync();

            var result = await _controller.DeleteTimesheet(1);

            Assert.IsType<OkObjectResult>(result);
        }
    }
}
