using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlEmployeeProjectRepository : IEmployeeProjectRepository
    {
        private readonly string _connectionString;
        public SqlEmployeeProjectRepository(IConfiguration configuration)
        {
            _connectionString = _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }
        public void Add(EmployeeProject employeeProject)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            SqlCommand command = new SqlCommand("insert into EmployeeProject(EmployeeNumber,ProjectID) values(@EmployeeNumber,@ProjectID)", connection);
            command.Parameters.AddWithValue("@ProjectID", employeeProject.ProjectID);
            command.Parameters.AddWithValue("@EmployeeNumber", employeeProject.EmployeeNumber);
            connection.Open();
            command.ExecuteNonQuery();
           

        }
        public void Update(EmployeeProject employeeProject)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
          
            string query = @"
            UPDATE EmployeeProject
            SET ProjectID = @ProjectID
            WHERE EmployeeNumber = @EmployeeNumber";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EmployeeNumber", employeeProject.EmployeeNumber);
            command.Parameters.AddWithValue("@ProjectID", employeeProject.ProjectID);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public bool Delete(string employeeNumber)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                DELETE FROM EmployeeProject
                WHERE EmployeeNumber = @EmployeeNumber";

            SqlCommand command = new SqlCommand(query, connection);
            connection.Open();
            command.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);

            int result=command.ExecuteNonQuery();
            return result>0;

        }

    }
}
