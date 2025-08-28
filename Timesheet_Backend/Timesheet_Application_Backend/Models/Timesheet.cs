using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Timesheet_Application_Backend.Models
{
    public class Timesheet
    {
        [Key]
        public int TimesheetId { get; set; }

        [Required]
        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required, Range(0, 24)]
        public double HoursWorked { get; set; }

        [Required, StringLength(500)]
        public string TaskDescription { get; set; } = string.Empty;

        public Employee? Employee { get; set; }
    }
}
