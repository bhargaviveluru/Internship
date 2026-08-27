using EmployeeDirectory.Entities.DTOs;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IRoleService
    {
        void AddRole(Role role);

        List<Role> GetRoles();

        bool RoleExists(string roleName, int locationDepartmentId);
        List<RoleDisplayDto> GetRolesDisplay();

    }
}