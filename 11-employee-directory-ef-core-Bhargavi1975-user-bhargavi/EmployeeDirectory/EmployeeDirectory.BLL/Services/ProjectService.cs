using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.DAL.Repositories;
using EmployeeDirectory.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.BLL.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public void AddProject(Project project)
        {
            _projectRepository.Add(project);
        }

        public async Task<List<Project>> GetProjects()
        {
            return await _projectRepository.GetAll();
        }

        public async Task<Project?> GetProjectByName(string projectName)
        {
            return await _projectRepository.GetByName(projectName);
        }

        public async Task<bool> ProjectExists(string projectName)
        {
            return await _projectRepository.ProjectExists(projectName);
        }
        

      
    }
}
