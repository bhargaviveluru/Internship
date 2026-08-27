using EmployeeDirectory.Entities.Models;

using EmployeeDirectory.Entities.DTOs;

namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IRoleRepository
    {
        void Add(Role role);

        List<Role> GetAll();
        List<RoleDisplayDto> GetRolesDisplay();
        bool RoleExists(string roleName, int locationDepartmentId);
    }
}