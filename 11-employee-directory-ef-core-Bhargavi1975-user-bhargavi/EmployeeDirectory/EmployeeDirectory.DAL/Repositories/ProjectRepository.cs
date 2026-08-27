using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Data;
using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.DAL.Repositories
{
    public class ProjectRepositoryRepository : IProjectRepository
    {
        private readonly AppDbContext _context;

        public ProjectRepositoryRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Project project)
        {
            _context.Projects.Add(project);
            _context.SaveChanges();
        }

        public async Task<List<Project>> GetAll()
        {
            return await _context.Projects.OrderBy(p => p.ProjectName).ToListAsync();
        }
        public async Task<Project?> GetByName(string projectName)
        {
            return await _context.Projects.FirstOrDefaultAsync(p => p.ProjectName == projectName);
        }

        public async Task<bool> ProjectExists(string projectName)
        {
            return await _context.Projects.AnyAsync(p =>
             p.ProjectName.Equals(projectName, StringComparison.OrdinalIgnoreCase));
        }
     
    }
}
