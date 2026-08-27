using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;
namespace EmployeeDirectory.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentrepository;

        public DepartmentService(IDepartmentRepository repo)
        {
            _departmentrepository = repo;
        }

        public List<Department> GetDepartments()
        {
            return _departmentrepository.GetDepartments();
        }

        public List<Department> GetDepartmentsByLocation(int locationId)
        {
            var departments = _departmentrepository.GetDepartments();

            return departments
                .Where(d => d.LocationId == locationId)
                .ToList();
        }
    }
}