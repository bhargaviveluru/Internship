using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IDepartmentService
    {
        void AddDepartment(Department department);

        List<Department> GetDepartments();

        Department? GetDepartmentByName(string departmentName);


        bool DepartmentExists(int locationId, string departmentName);
    }
}