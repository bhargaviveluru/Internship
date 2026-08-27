using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.BLL.Services
{
    public class EmployeeProjectService : IEmployeeProjectService
    {
        private readonly IEmployeeProjectRepository _employeeProjectRepository;

        public EmployeeProjectService(IEmployeeProjectRepository employeeProjectRepository)
        {
            _employeeProjectRepository = employeeProjectRepository;
        }

        public void AddEmployeeProject(EmployeeProject employeeProject)
        {
            _employeeProjectRepository.Add(employeeProject);
        }
        public async Task UpdateEmployeeProject(EmployeeProject employeeProject)
        {
            await _employeeProjectRepository.Update(employeeProject);
        }

        public async Task<bool> DeleteEmployeeProject(string employeeNumber)
        {
            return await _employeeProjectRepository.Delete(employeeNumber);
        }
    }
}
