using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IDepartmentService
    {
        List<Department> GetDepartments();
        List<Department> GetDepartmentsByLocation(int locationId);
    }
}
