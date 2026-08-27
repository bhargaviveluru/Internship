using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Data;
using EmployeeDirectory.Entities.DTOs;
using EmployeeDirectory.Entities.Models;

using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repositories
{
    public class RoleRepository : IRoleRepository
    {

        private readonly AppDbContext _context;

        public RoleRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Role role)
        {
            _context.Roles.Add(role);
            _context.SaveChanges();
        }

        public async Task<List<Role>> GetAll()
        {
            return await _context.Roles.OrderBy(r => r.RoleName).ToListAsync();
        }

        public async Task<bool> RoleExists(string roleName, int locationDepartmentId)
        {
            return await _context.Roles.AnyAsync(r =>
                r.RoleName == roleName &&
                r.LocationDepartmentId == locationDepartmentId);
        }
       
        public async Task<List<RoleDisplayDto>> GetRolesDisplay()
        {
            return await _context.Roles
                .Select(r => new RoleDisplayDto
                {
                    RoleName = r.RoleName,

                    LocationName =
                        r.LocationDepartment.Location!.LocationName,

                    DepartmentName =
                        r.LocationDepartment.Department!.DepartmentName
                })
                .ToListAsync();
        }
    }
}
