using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;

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

        public List<Project> GetProjects()
        {
            return _projectRepository.GetAll();
        }

        public Project? GetProjectByName(string projectName)
        {
            return _projectRepository.GetByName(projectName);
        }

        public bool ProjectExists(string projectName)
        {
            List<Project> projects = _projectRepository.GetAll();

            return projects.Any(p =>
                p.ProjectName.Equals(projectName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
