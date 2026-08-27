using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.DAL.Interfaces
{
    using EmployeeDirectory.Entities.Models;
    using System.Collections.Generic;
    public interface IRoleRepository
    {
        void AddRole(Role role);
        List<Role> GetAllRoles();

    }
}
