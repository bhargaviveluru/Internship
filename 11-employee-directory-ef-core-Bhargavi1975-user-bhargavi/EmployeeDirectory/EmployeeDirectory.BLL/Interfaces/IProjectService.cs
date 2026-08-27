using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IProjectService
    {
        void AddProject(Project project);
        Task<List<Project>> GetProjects();
        Task<Project?> GetProjectByName(string projectName);
       
        Task<bool> ProjectExists(string projectName);
       
    }
}
