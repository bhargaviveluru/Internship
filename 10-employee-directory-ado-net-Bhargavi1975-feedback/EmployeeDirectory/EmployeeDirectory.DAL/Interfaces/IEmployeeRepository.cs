
using EmployeeDirectory.Entities.DTO;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);
        List<Employee> GetAll();
      
        Employee GetById(string employeeId);
        void Update(Employee employee);

        bool DeleteEmployee(string employeeNumber);


        bool EmailExists(string email);
        EmployeeDetailsDto? GetEmployeeDetailsById(string employeeId);
        void UpdateEmployeeManager(string employeeNumber, string? managerId);


    }
}
