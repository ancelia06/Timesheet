using Timesheet_Application_Backend.Models;

namespace Timesheet_Application_Backend.Services
{
    public interface IEmployeeService
    {
        Task<Employee?> GetEmployeeByIdAsync(int id);
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<bool> RegisterEmployeeAsync(Employee employee);
        Task<Employee?> LoginAsync(string email, string password);
        Task UpdateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int id);
    }
}
