using System;
using System.Collections.Generic;
using System.Text;
using EmployeeDirectory.Entities.Models;
using System.Collections.Generic;
using EmployeeDirectory.Entities.DTOs;

namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IEmployeeService
    {
        void AddEmployee(Employee emp);
        Employee GetEmployeeByEmpNo(string empNo);
        List<Employee> GetAllEmployees();
        List<EmployeeDTO> GetEmployeeList();
        void UpdateEmployee(Employee emp);
        void DeleteEmployee(string empNo);
     


    }
}
