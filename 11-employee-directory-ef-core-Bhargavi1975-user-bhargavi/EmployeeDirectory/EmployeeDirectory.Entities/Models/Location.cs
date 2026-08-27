
namespace EmployeeDirectory.Entities.Models
    {
        public class Location
        {
            public int LocationId { get; set; }
            public string LocationName { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public virtual ICollection<LocationDepartment> LocationDepartments { get; set; }= new List<LocationDepartment>();


    }
}

