using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.DTOs;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public void AddRole(Role role)
        {
         
            _roleRepository.Add(role);
        }

        public async Task<List<Role>> GetRoles()
        {
            return await _roleRepository.GetAll();
        }

        public async Task<bool> RoleExists(string roleName, int locationDepartmentId)
        {
            return await _roleRepository.RoleExists(roleName, locationDepartmentId);
        }
        public async Task<List<RoleDisplayDto>> GetRolesDisplay()
        {
            return await _roleRepository.GetRolesDisplay();
        }
    }
}