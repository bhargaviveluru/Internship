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

        public List<Role> GetRoles()
        {
            return _roleRepository.GetAll();
        }

        public bool RoleExists(string roleName, int locationDepartmentId)
        {
            return _roleRepository.RoleExists(roleName, locationDepartmentId);
        }
        public List<RoleDisplayDto> GetRolesDisplay()
        {
            return _roleRepository.GetRolesDisplay();
        }
    }
}