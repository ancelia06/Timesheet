using Timesheet_Application_Backend.Models;
using Timesheet_Application_Backend.Repositories;
using BCrypt.Net;

namespace Timesheet_Application_Backend.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id) =>
            await _employeeRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync() =>
            await _employeeRepository.GetAllAsync();

        public async Task<bool> RegisterEmployeeAsync(Employee employee)
        {
            var exists = await _employeeRepository.GetByEmailAsync(employee.Email);
            if (exists != null) return false;

            employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(employee.PasswordHash);
            await _employeeRepository.AddAsync(employee);
            await _employeeRepository.SaveChangesAsync();
            return true;
        }

        public async Task<Employee?> LoginAsync(string email, string password)
        {
            var employee = await _employeeRepository.GetByEmailAsync(email);
            if (employee != null && BCrypt.Net.BCrypt.Verify(password, employee.PasswordHash))
                return employee;
            return null;
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _employeeRepository.Update(employee);
            await _employeeRepository.SaveChangesAsync();
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee != null)
            {
                _employeeRepository.Delete(employee);
                await _employeeRepository.SaveChangesAsync();
            }
        }
    }
}
