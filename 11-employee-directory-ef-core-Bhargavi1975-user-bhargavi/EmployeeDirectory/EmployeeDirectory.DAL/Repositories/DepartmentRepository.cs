using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;

using EmployeeDirectory.Data;
namespace EmployeeDirectory.DAL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public async Task<List<Department>> GetAll()
        {
            return await _context.Departments
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();
        }

        public async Task<bool> DepartmentExists(int locationId, string departmentName)
        {
            return await _context.LocationDepartments
                .AnyAsync(ld =>
                    ld.LocationId == locationId &&
                    ld.Department!.DepartmentName == departmentName);
        }
        public async Task<Department?> GetByName(string departmentName)
        {
            return await _context.Departments.FirstOrDefaultAsync(d => d.DepartmentName == departmentName);
        }

    }
}
