using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IEmployeeRoleService
    {
        void AddEmployeeRole(EmployeeRole employeeRole);
        void UpdateEmployeeRole(string employeeNumber, int roleId);
       bool DeleteEmployeeRole(string employeeNumber);







    }
}