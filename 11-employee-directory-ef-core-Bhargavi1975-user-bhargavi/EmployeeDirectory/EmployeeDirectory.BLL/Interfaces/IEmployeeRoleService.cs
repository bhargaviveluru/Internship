using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IEmployeeRoleService
    {
        void AddEmployeeRole(EmployeeRole employeeRole);
        Task UpdateEmployeeRole(string employeeNumber, int roleId);
        Task<bool> DeleteEmployeeRole(string employeeNumber);






    }
}