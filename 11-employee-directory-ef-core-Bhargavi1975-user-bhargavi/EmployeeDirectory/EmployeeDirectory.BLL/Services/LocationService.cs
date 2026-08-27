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

        public async Task<List<Location>> GetLocations()
        {
            return await _locationRepository.GetAll();
        }

        public async Task<bool> LocationExists(string locationName)
        {
            return await _locationRepository.LocationExists(locationName);
        }

        public async Task<Location?> GetLocationByName(string locationName)
        {
            return await _locationRepository.GetByName(locationName);
        }
    }
}
