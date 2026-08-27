using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface IProjectService
    {
        void AddProject(Project project);

        List<Project> GetProjects();

        Project? GetProjectByName(string projectName);

        bool ProjectExists(string projectName);
    }
}
