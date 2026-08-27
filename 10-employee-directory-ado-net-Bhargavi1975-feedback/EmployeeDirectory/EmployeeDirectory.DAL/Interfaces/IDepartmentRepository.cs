using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IDepartmentRepository
    {
        void Add(Department department);
        List<Department> GetAll();
        Department? GetByName(string departmentName);
        bool DepartmentExists(int locationId, string departmentName);
    }
}