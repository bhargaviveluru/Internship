using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Services
{
    public class LocationDepartmentService : ILocationDepartmentService
    {
        private readonly ILocationDepartmentRepository _locationDepartmentRepository;

        public LocationDepartmentService(
            ILocationDepartmentRepository locationDepartmentRepository)
        {
            _locationDepartmentRepository = locationDepartmentRepository;
        }

        public void AddLocationDepartment(LocationDepartment locationDepartment)
        {
            _locationDepartmentRepository.Add(locationDepartment);
        }

        public bool LocationDepartmentExists(int locationId, int departmentId)
        {
            return _locationDepartmentRepository.LocationDepartmentExists(locationId, departmentId);
        }

        public List<Department> GetDepartmentsByLocation(int locationId)
        {
            return _locationDepartmentRepository.GetDepartmentsByLocation(locationId);
        }

        public LocationDepartment? GetLocationDepartment(int locationId, int departmentId)
        {
            return _locationDepartmentRepository.Get(locationId, departmentId);
        }

      
    }
}
