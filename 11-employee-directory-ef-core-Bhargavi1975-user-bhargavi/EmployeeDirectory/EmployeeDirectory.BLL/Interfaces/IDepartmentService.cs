using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IDepartmentService
    {
        void AddDepartment(Department department);
        Task<List<Department>> GetDepartments();
        Task<Department?> GetDepartmentByName(string departmentName);
        Task<bool> DepartmentExists(int locationId, string departmentName);
    }
}