using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;
namespace EmployeeDirectory.BLL.Services
{
    public class EmployeeRoleService : IEmployeeRoleService
    {
        private readonly IEmployeeRoleRepository _employeeRoleRepository;

        public EmployeeRoleService(IEmployeeRoleRepository employeeRoleRepository)
        {
            _employeeRoleRepository = employeeRoleRepository;
        }

        public void AddEmployeeRole(EmployeeRole employeeRole)
        {
          
            _employeeRoleRepository.Add(employeeRole);
        }
      
        public async Task UpdateEmployeeRole(string employeeNumber, int roleId)
        {
            bool updated =
                await _employeeRoleRepository.Update(employeeNumber, roleId);

            if (!updated)
            {
                throw new Exception("Employee role not found.");
            }
        }

        public async Task<bool> DeleteEmployeeRole(string employeeNumber)
        {
           return  await _employeeRoleRepository.Delete(employeeNumber);
        }

    }
}
