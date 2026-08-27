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
        public void UpdateEmployeeRole(string employeeNumber, int roleId)
        {
            _employeeRoleRepository.Update(employeeNumber, roleId);
        }

        public bool DeleteEmployeeRole(string employeeNumber)
        {
           return  _employeeRoleRepository.Delete(employeeNumber);
        }

    }
}
