using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlDepartmentRepository : IDepartmentRepository
    { 
        private readonly string _connectionString;
        public SqlDepartmentRepository(IConfiguration configuration)
        {
            _connectionString = _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }
        public void Add(Department department)
        {
            using SqlConnection connection = new SqlConnection(_connectionString); ;

            string query = @"INSERT INTO Department(DepartmentName)
                             VALUES(@DepartmentName)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public List<Department> GetAll()
        {
            List<Department> departments = new List<Department>();

            using SqlConnection connection = new SqlConnection(_connectionString); ;
          
            string query = "SELECT * FROM Department";

            using SqlCommand command = new SqlCommand(query, connection);
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {

                Department department = new Department
                {
                    DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                    DepartmentName = reader["DepartmentName"].ToString()!
                };

                departments.Add(department);
            }

            return departments;
        }

        public bool DepartmentExists(int locationId, string departmentName)
        {
            using SqlConnection connection = new SqlConnection(_connectionString); ;
            string query = @"
                SELECT COUNT(*)
                FROM Department d
                INNER JOIN LocationDepartment ld
                ON d.DepartmentID = ld.DepartmentID
                WHERE ld.LocationID = @LocationID
                AND d.DepartmentName = @DepartmentName";

             SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationID", locationId);
            command.Parameters.AddWithValue("@DepartmentName", departmentName);
            connection.Open();
            int count = (int)command.ExecuteScalar();

            return count > 0;
        }
        public Department? GetByName(string departmentName)
        {
            using SqlConnection connection = new SqlConnection(_connectionString); 
        
            string query = @"SELECT DepartmentID, DepartmentName
                     FROM Department
                     WHERE DepartmentName = @DepartmentName";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DepartmentName", departmentName);
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                Department department = new Department
                {
                    DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                    DepartmentName = reader["DepartmentName"].ToString()!
                };

                return department;
            }

            return null;
        }

    }
}
