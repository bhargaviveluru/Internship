using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;
using EmployeeDirectory.Entities.DTO;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IEmployeeService
    {
        void AddEmployee(Employee employee);

        bool EmailExists(string email);
        string GenerateEmployeeNumber();
        List<Employee> GetEmployees();
        //void UpdateEmployee(Employee employee);
        Employee GetEmployeeById(string employeeId);

        void UpdateEmployee(Employee employee);

        EmployeeDetailsDto? GetEmployeeDetailsById(string employeeId);

        void UpdateEmployeeManager(string employeeNumber, string? managerId);
        bool DeleteEmployee(string employeeNumber);

    }
}
