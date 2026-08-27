using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IProjectRepository
    {
        void Add(Project project);
        List<Project> GetAll();
        Project? GetByName(string projectName);
    }
}