using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Entities.Models;
namespace EmployeeDirectory.BLL.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationrepository;

        public LocationService(ILocationRepository repository)
        {
            _locationrepository = repository;
        }

        public List<Location> GetLocations()
        {
            return _locationrepository.GetLocations();
        }
    }
}