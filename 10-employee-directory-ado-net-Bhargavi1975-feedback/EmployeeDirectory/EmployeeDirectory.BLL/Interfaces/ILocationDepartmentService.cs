using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface ILocationDepartmentService
    {
        void AddLocationDepartment(LocationDepartment locationDepartment);

        bool LocationDepartmentExists(int locationId, int departmentId);

        List<Department> GetDepartmentsByLocation(int locationId);

       
        LocationDepartment? GetLocationDepartment(int locationId, int departmentId);
       
    }
}