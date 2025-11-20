using hrms_backend.Controllers;
using hrms_backend.Data;
using hrms_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace hrms_backend.tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly AppDbContext _context;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _controller = new AuthController(_context);
        }

        // Helper to create valid employee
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

        // Missing Credentials
        [Fact]
        public void Login_ReturnsBadRequest_WhenEmailOrPasswordMissing()
        {
            var request = new AuthController.LoginRequest
            {
                Email = "",
                Password = ""
            };

            var result = _controller.Login(request);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Email does not exist
        [Fact]
        public void Login_ReturnsUnauthorized_WhenEmailNotFound()
        {
            var request = new AuthController.LoginRequest
            {
                Email = "notfound@example.com",
                Password = "pass123"
            };

            var result = _controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        // Wrong password
        [Fact]
        public void Login_ReturnsUnauthorized_WhenWrongPassword()
        {
            var employee = CreateValidEmployee();
            _context.employees.Add(employee);
            _context.SaveChanges();

            var request = new AuthController.LoginRequest
            {
                Email = employee.Email,
                Password = "WrongPassword"
            };

            var result = _controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        // Successful Login
        [Fact]
        public void Login_ReturnsOk_WhenCredentialsAreCorrect()
        {
            var employee = CreateValidEmployee();
            _context.employees.Add(employee);
            _context.SaveChanges();

            var request = new AuthController.LoginRequest
            {
                Email = employee.Email,
                Password = employee.Password
            };

            var result = _controller.Login(request);

            var ok = Assert.IsType<OkObjectResult>(result);

            var value = ok.Value;
            var messageProp = value.GetType().GetProperty("message");
            var idProp = value.GetType().GetProperty("EmployeeId");

            Assert.Equal("Login successful!", messageProp.GetValue(value)?.ToString());
            Assert.Equal(employee.EmployeeId, idProp.GetValue(value));
        }
    }
}
