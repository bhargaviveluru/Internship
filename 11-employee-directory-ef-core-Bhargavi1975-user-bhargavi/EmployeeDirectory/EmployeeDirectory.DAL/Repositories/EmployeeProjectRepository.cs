using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Data;
using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repositories
{
    public class EmployeeProjectRepository : IEmployeeProjectRepository
    {
        private readonly AppDbContext _context;
        public EmployeeProjectRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(EmployeeProject employeeProject)
        {
            _context.EmployeeProjects.Add(employeeProject);
            
        }
        public async Task Update(EmployeeProject employeeProject)
        {
             _context.EmployeeProjects.Update(employeeProject);
            await _context.SaveChangesAsync();
        }

        public async  Task<bool> Delete(string employeeNumber)
        {
            var employeeProjects = await _context.EmployeeProjects
                .Where(ep => ep.EmployeeNumber == employeeNumber)
                .ToListAsync();

            if (!employeeProjects.Any())
            {
                return false;
            }

            _context.EmployeeProjects.RemoveRange(employeeProjects);
            return true;
        }

    }
}
