using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace hrms_backend.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }                // Unique employee ID
        public string Name { get; set; }                   // Employee name
        public string Email { get; set; }                  // Employee email
        public string Phone { get; set; }                  // Employee phone number
        public string Department { get; set; }             // Department name
        public string Password { get; set; }               // Hashed password
        public DateOnly JoiningDate { get; set; }          // Date of joining the company
        public string EmploymentType { get; set; }         // Full-time, Part-time, Contractor, internship etc.

        // Hierarchy
        public int? ManagerId { get; set; }                // Employee ID of manager (nullable)
        public List<int>? MyJuniors { get; set; }          // List of employee IDs who report to this employee

        // Role & Permissions
        public bool IsAdmin { get; set; } = false;         // True if HR/admin user

        // Leave Data
        public int TotalLeaves { get; set; } = 60;         // Same for all employees (default yearly quota)

        [JsonIgnore]
        public int LeavesRemaining { get; set; }           // Dynamic: updated when leaves are approved/cancelled

        [JsonIgnore]
        public int LeavesTaken { get; set; }               // Dynamic: total leaves taken (computed)

        // Navigation Data

        [JsonIgnore]
        public List<Leave>? Leaves { get; set; }           // All leave records for this employee

        [JsonIgnore]
        public List<Timesheet>? Timesheets { get; set; }   // All timesheet entries for this employee
    }
}
