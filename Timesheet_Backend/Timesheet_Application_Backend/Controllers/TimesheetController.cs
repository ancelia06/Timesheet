using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Timesheet_Application_Backend.Models;
using Timesheet_Application_Backend.Services;

namespace Timesheet_Application_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TimesheetController : ControllerBase
    {
        private readonly ITimesheetService _timesheetService;

        public TimesheetController(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }
        
        //model 
        public class TimesheetDto
        {
            public DateTime Date { get; set; }
            public double HoursWorked { get; set; }
            public string TaskDescription { get; set; } = string.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyTimesheets()
        {
            var employeeId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var timesheets = await _timesheetService.GetTimesheetsForEmployeeAsync(employeeId);
            return Ok(timesheets);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TimesheetDto dto)
        {
            var employeeId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var timesheet = new Timesheet
            {
                EmployeeId = employeeId,
                Date = dto.Date.Date,
                HoursWorked = dto.HoursWorked,
                TaskDescription = dto.TaskDescription
            };

            var created = await _timesheetService.AddTimesheetAsync(timesheet);
            return Ok(created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TimesheetDto dto)
        {
            var employeeId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existing = await _timesheetService.GetTimesheetByIdAsync(id);
            if (existing == null) return NotFound();
            if (existing.EmployeeId != employeeId) return Forbid();

            existing.Date = dto.Date.Date;
            existing.HoursWorked = dto.HoursWorked;
            existing.TaskDescription = dto.TaskDescription;

            await _timesheetService.UpdateTimesheetAsync(existing);
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employeeId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existing = await _timesheetService.GetTimesheetByIdAsync(id);
            if (existing == null) return NotFound();
            if (existing.EmployeeId != employeeId) return Forbid();

            await _timesheetService.DeleteTimesheetAsync(id);
            return NoContent();
        }
    }
}
