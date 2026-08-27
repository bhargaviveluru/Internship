using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public void AddDepartment(Department department)
        {
            _departmentRepository.Add(department);
        }

        public async Task<List<Department>> GetDepartments()
        {
            return await _departmentRepository.GetAll();
        }

        public async Task<Department?> GetDepartmentByName(string departmentName)
        {
            return await _departmentRepository.GetByName(departmentName);
        }

        public async Task<bool> DepartmentExists(int locationId, string departmentName)
        {
            return await _departmentRepository.DepartmentExists(locationId, departmentName);
        }
    }
}
