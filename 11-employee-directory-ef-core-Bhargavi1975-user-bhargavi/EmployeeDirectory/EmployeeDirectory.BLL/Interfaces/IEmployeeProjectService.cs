using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IEmployeeProjectService
    {
        void AddEmployeeProject(EmployeeProject employeeProject);
        Task UpdateEmployeeProject(EmployeeProject employeeProject);
        Task<bool> DeleteEmployeeProject(string employeeNumber);
    }
}
