using System;
using System.Collections.Generic;
using System.Text;
namespace EmployeeDirectory.Entities.Models
{
    public class Employee
    {
        public string EmpNo { get; set; }          
        public string FirstName { get; set; }      
        public string LastName { get; set; }      
        public DateTime DateOfBirth { get; set; }  
        public string Email { get; set; }          
        public string Mobile { get; set; }         
        public DateTime JoiningDate { get; set; }  
        public string Location { get; set; }       
        public string JobTitle { get; set; }       
        public string Department { get; set; }     
        public string Manager { get; set; }       
        public string Project { get; set; }        

      
        public string FullName => $"{FirstName} {LastName}";
    }
}