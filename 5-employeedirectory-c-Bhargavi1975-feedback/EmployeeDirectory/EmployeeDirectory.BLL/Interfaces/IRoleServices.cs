
using EmployeeDirectory.Entities.Models;
namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IRoleService
    {
        void AddRole(Role role);
        List<Role> GetAllRoles();
        List<Role> GetRolesByDepartment(string location,string department);

        bool LocationExists(string location);

        bool DepartmentExists(int locationId, string department);

        bool JobTitleExists(int departmentId, string roleName);

    }
}