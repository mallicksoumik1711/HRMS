using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace hrms_backend.Models
{
    public class Leave
    {
        [Key]
        public int LeaveId { get; set; }                  
        public int EmployeeId { get; set; }                 
        public string Title { get; set; }                
        public DateOnly FromDate { get; set; }            
        public DateOnly ToDate { get; set; }              
        public string Reason { get; set; }                 
        public string? Description { get; set; }            
        public string Status { get; set; } = "Pending";     
        [JsonIgnore]
        public Employee? Employee { get; set; }          
    }
}
