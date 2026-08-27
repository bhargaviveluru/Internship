using EmployeeDirectory.Entities.Models;

using EmployeeDirectory.Entities.DTOs;

namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IRoleRepository
    {
        void Add(Role role);
        Task<List<Role>> GetAll();
      
        Task<List<RoleDisplayDto>> GetRolesDisplay();
        Task<bool> RoleExists(string roleName, int locationDepartmentId);
       
    }
}