using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Data;
using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;


namespace EmployeeDirectory.DAL.Repositories
{
    public class LocationDepartmentRepository : ILocationDepartmentRepository
    {
        private readonly AppDbContext _context;

        public LocationDepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(LocationDepartment locationDepartment)
        {
            _context.LocationDepartments.Add(locationDepartment);
            _context.SaveChanges();
        }
        public async Task<bool> LocationDepartmentExists(int locationId, int departmentId)
        {
            return await _context.LocationDepartments.AnyAsync(ld =>
                ld.LocationId == locationId &&
                ld.DepartmentId == departmentId);
        }

        public async  Task<List<Department?>> GetDepartmentsByLocation(int locationId)
        {
            return await _context.LocationDepartments
                .Where(ld => ld.LocationId == locationId)
                .Select(ld => ld.Department)
                .ToListAsync()!;
        }
        public async Task<LocationDepartment?> Get(int locationId, int departmentId)
        {
            return await _context.LocationDepartments
                .FirstOrDefaultAsync(ld =>
                    ld.LocationId == locationId &&
                    ld.DepartmentId == departmentId);
        }




    }
}
