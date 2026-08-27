using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Data;
using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;


namespace EmployeeDirectory.DAL.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly AppDbContext _context;

        public LocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Location location)
        {
            _context.Locations.Add(location);
            _context.SaveChanges();

        }


        public async Task<List<Location>> GetAll()
        {
            return await _context.Locations
                .OrderBy(l => l.LocationName)
                .ToListAsync();
        }
        public async Task<bool> LocationExists(string locationName)
        {
            return await _context.Locations.AnyAsync(l => l.LocationName == locationName);
        }

        public async Task<Location?> GetByName(string locationName)
        {
            return await _context.Locations.FirstOrDefaultAsync(l => l.LocationName == locationName);
        }

    }
}
