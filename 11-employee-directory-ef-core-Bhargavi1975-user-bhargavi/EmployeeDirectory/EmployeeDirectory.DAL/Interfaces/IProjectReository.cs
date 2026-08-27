using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IProjectRepository
    {
        void Add(Project project);
        Task<List<Project>> GetAll();
        Task<Project?> GetByName(string projectName);
        Task<bool> ProjectExists(string projectName);
    }
}