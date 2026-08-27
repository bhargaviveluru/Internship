using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Data;
using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;


namespace EmployeeDirectory.DAL.Repositories
{
    public class EmployeeRoleRepository : IEmployeeRoleRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRoleRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(EmployeeRole employeeRole)
        {
            _context.EmployeeRoles.Add(employeeRole);
           
        }

        public async Task<EmployeeRole?> Get(string employeeNumber)
        {
            return await _context.EmployeeRoles.FirstOrDefaultAsync(er => er.EmployeeNumber == employeeNumber);
        }
      
        public async Task<bool> Update(string employeeNumber, int roleId)
        {
            EmployeeRole? employeeRole = await _context.EmployeeRoles
                .FirstOrDefaultAsync(er => er.EmployeeNumber == employeeNumber);

            if (employeeRole == null)
            {
                return false;
            }

            employeeRole.RoleId = roleId;

            _context.SaveChanges();

            return true;
        }

        public async Task<bool> Delete(string employeeNumber)
        {
            EmployeeRole? employeeRole = await _context.EmployeeRoles
                .FirstOrDefaultAsync(er => er.EmployeeNumber == employeeNumber);

            if (employeeRole == null)
            {
                return false;
            }

            _context.EmployeeRoles.Remove(employeeRole);
          

            return true;
        }
    }
}