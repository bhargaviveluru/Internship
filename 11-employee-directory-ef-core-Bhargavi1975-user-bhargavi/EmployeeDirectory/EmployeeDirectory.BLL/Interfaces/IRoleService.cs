using EmployeeDirectory.Entities.DTOs;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IRoleService
    {
        void AddRole(Role role);
        Task<List<Role>> GetRoles();
        Task<bool> RoleExists(string roleName, int locationDepartmentId);
        Task<List<RoleDisplayDto>> GetRolesDisplay();
    }
}