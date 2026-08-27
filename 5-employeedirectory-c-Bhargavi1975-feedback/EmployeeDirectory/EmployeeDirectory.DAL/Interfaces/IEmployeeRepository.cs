using System;
using System.Collections.Generic;
using System.Text;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        void AddEmployee(Employee emp);
        Employee GetEmployeeByEmpNo(string empNo);
        List<Employee> GetAllEmployees();
        void UpdateEmployee(Employee emp);
        void DeleteEmployee(string empNo);
    }
}
