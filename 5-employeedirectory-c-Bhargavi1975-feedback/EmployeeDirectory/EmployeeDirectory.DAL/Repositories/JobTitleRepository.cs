using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.DAL.Helpers;
using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.DAL.Repositories
{
    public class JobTitleRepository : IJobTitleRepository
    {
        private readonly string filePath =Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "jobTitles.json");

        public List<JobTitle> GetJobTitles()
        {
            try
            {
                return FileReader.ReadFromFile<JobTitle>(filePath);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        public void SaveJobTitles(List<JobTitle> jobTitles)
        {
            try
            {
                FileReader.SaveToFile(filePath, jobTitles);
            }
            catch (Exception)
            {
                throw; 
            }
        }
    }
}

















