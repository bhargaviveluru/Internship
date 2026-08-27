using EmployeeDirectory.DAL.Helpers;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.DAL.Repositories

{
    public class LocationRepository : ILocationRepository
    {
        private readonly string filePath =Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "locations.json");

        public List<Location> GetLocations()
        {
            try
            {
                return FileReader.ReadFromFile<Location>(filePath);
            }
            catch (Exception)
            {
                throw; 
        }
        }

        public void SaveLocations(List<Location> locations)
        {
            try
            {
                FileReader.SaveToFile(filePath, locations);
            }
            catch (Exception)
            {
                throw; 
        }
        }
    }
}