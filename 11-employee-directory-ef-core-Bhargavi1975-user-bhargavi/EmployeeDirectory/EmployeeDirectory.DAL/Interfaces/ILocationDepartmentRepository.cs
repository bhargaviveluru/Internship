using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface ILocationDepartmentRepository
    {
        void Add(LocationDepartment locationDepartment);

        // bool LocationDepartmentExists(int locationId, int departmentId);
        Task<bool> LocationDepartmentExists(int locationId, int departmentId);

        //List<Department> GetDepartmentsByLocation(int locationId);
        Task<List<Department?>> GetDepartmentsByLocation(int locationId);
        //LocationDepartment? Get(int locationId, int departmentId);
        Task<LocationDepartment?> Get(int locationId, int departmentId);



    }
}