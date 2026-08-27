using System;
using System.Collections.Generic;
using System.Text;

using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IDepartmentRepository
    {
        List<Department> GetDepartments();
        void SaveDepartments(List<Department> departments);

    }
}