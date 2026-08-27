using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;
using EmployeeDirectory.Entities.DTO;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IEmployeeService
    {
        Task AddEmployee(Employee employee, int roleId, int projectId);
        Task<bool> EmailExists(string email);
        Task<string> GenerateEmployeeNumber();
        Task<List<Employee>> GetEmployees();
  
        Task<Employee?> GetEmployeeByIdAsync(string employeeId);

        Task UpdateEmployee(UpdateEmployeeDto employeeDto);

        Task<EmployeeDetailsDto> GetEmployeeDetailsById(string employeeId);
        Task<UpdateEmployeeDto> UpdateEmployeeDetailsById(string employeeId);
     
        Task UpdateEmployeeManager(string employeeNumber, string? managerId);
     
        Task<bool> DeleteEmployee(string employeeNumber);

    }
}
