
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.DAL.Helpers;
namespace EmployeeDirectory.DAL.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly string filePath =Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roles.json");
        private List<Role> _roles;
        public RoleRepository()
        {
            try
            {
                _roles = FileReader.ReadFromFile<Role>(filePath);
            }
            catch (Exception)
            {
                throw; 
    }
        }
        public List<Role> GetAllRoles()
        {
            return _roles;
        }

        public void AddRole(Role role)
        {
            try
            {
                _roles.Add(role);
                FileReader.SaveToFile(filePath, _roles);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}