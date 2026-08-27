using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface ILocationDepartmentService
    {
        void AddLocationDepartment(LocationDepartment locationDepartment);
        Task<bool> LocationDepartmentExists(int locationId, int departmentId);
        Task<List<Department?>> GetDepartmentsByLocation(int locationId);
        Task<LocationDepartment?> GetLocationDepartment(int locationId, int departmentId);


    }
}