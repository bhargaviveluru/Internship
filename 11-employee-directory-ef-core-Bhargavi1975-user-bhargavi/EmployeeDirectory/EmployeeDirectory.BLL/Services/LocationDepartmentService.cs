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

        public  async  Task<bool> LocationDepartmentExists(int locationId, int departmentId)
        {
            return await _locationDepartmentRepository.LocationDepartmentExists(locationId, departmentId);
        }

        public async  Task<List<Department?>> GetDepartmentsByLocation(int locationId)
        {
            return await _locationDepartmentRepository.GetDepartmentsByLocation(locationId);
        }

        public async Task<LocationDepartment?> GetLocationDepartment(int locationId, int departmentId)
        {
            return await _locationDepartmentRepository.Get(locationId, departmentId);
        }

      
    }
}
