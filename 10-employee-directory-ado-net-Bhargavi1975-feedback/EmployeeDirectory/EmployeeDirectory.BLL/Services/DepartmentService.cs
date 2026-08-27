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

        public List<Department> GetDepartments()
        {
            return _departmentRepository.GetAll();
        }

        public Department? GetDepartmentByName(string departmentName)
        {
            return _departmentRepository.GetByName(departmentName);
        }

        public bool DepartmentExists(int locationId, string departmentName)
        {
            return _departmentRepository.DepartmentExists(locationId, departmentName);
        }
    }
}
