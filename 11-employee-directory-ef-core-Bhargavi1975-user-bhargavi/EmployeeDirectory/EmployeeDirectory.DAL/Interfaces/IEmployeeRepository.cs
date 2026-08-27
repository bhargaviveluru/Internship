
using EmployeeDirectory.Entities.DTO;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);
        Task<Employee?> GetByIdAsync(string employeeId);

        Task<bool> Update(Employee employee);
        Task<bool> DeleteEmployee(string employeeNumber);

        Task<bool> EmailExists(string email);
        Task<Employee?> GetEmployeeDetailsById(string employeeId);
     
        Task<Employee?> UpdateEmployeeDetailsById(string employeeId);
        Task<bool> UpdateEmployeeManager(string employeeNumber, string? managerId);
       
        Task<List<Employee>> GetEmployeesByManagerId(string managerId);



    }
}
