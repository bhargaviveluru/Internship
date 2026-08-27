using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IDepartmentRepository
    {
        void Add(Department department);
        Task<List<Department>> GetAll();
        Task<Department?> GetByName(string departmentName);
        Task<bool> DepartmentExists(int locationId, string departmentName);
    }
}