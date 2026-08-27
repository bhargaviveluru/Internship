using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;
namespace EmployeeDirectory.BLL.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;
        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }
        public void AddLocation(Location location)
        {
            _locationRepository.Add(location);
        }

        public List<Location> GetLocations()
        {
            return _locationRepository.GetAll();
        }

        public bool LocationExists(string locationName)
        {
            return _locationRepository.LocationExists(locationName);
        }

        public Location? GetLocationByName(string locationName)
        {
            return _locationRepository.GetByName(locationName);
        }
    }
}
