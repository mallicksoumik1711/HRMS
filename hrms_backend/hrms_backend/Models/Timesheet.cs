using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace hrms_backend.Models
{
    public class Timesheet
    {
        [Key]
        public int TimesheetId { get; set; }

        // Foreign Key
        public int EmployeeId { get; set; }

        // Timesheet Details
        public DateOnly Date { get; set; }
        public string Project { get; set; } = string.Empty;
        public string TaskDetail { get; set; } = string.Empty;
        public decimal HoursWorked { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // Approved, Pending

        // Navigation Property
        [JsonIgnore]
        public Employee? Employee { get; set; }
    }
}