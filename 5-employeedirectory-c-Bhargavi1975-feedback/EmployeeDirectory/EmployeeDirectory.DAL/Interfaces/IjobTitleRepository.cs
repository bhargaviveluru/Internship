using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;
public interface IJobTitleRepository
{
    List<JobTitle> GetJobTitles();
    void SaveJobTitles(List<JobTitle> jobTitles);
}