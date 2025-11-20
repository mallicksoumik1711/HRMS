using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace hrms_backend.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }              
        public string Name { get; set; }                
        public string Email { get; set; }               
        public string Phone { get; set; }               
        public string Department { get; set; }          
        public string Password { get; set; }        
        public DateOnly JoiningDate { get; set; }       
        public string EmploymentType { get; set; }        
        public int? ManagerId { get; set; }                
        public List<int>? MyJuniors { get; set; }   
        public bool IsAdmin { get; set; } = false;         

        public int TotalLeaves { get; set; } = 60;        

        [JsonIgnore]
        public int LeavesRemaining { get; set; }          

        [JsonIgnore]
        public int LeavesTaken { get; set; } 

        [JsonIgnore]
        public List<Leave>? Leaves { get; set; }           

        [JsonIgnore]
        public List<Timesheet>? Timesheets { get; set; }   
    }
}
