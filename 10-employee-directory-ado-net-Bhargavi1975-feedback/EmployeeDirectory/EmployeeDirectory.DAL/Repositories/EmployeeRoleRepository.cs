using EmployeeDirectory.DAL.Interfaces;


namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlEmployeeRoleRepository : IEmployeeRoleRepository
    {
        private readonly string _connectionString;
        public SqlEmployeeRoleRepository(IConfiguration configuration)
        {
            _connectionString = _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }
        public void Add(EmployeeRole employeeRole)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("insert into EmployeeRole(EmployeeNumber,RoleID,Date) values(@EmployeeNumber,@RoleID,GETDATE())", con);

            cmd.Parameters.AddWithValue("@EmployeeNumber", employeeRole.EmployeeNumber);
            cmd.Parameters.AddWithValue("@RoleID", employeeRole.RoleID);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now);
            con.Open();
            cmd.ExecuteNonQuery();
        }
        public EmployeeRole Get(int employeeId)
        {
            EmployeeRole? employeeRole = null;
            using SqlConnection connection = new SqlConnection(_connectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM EmployeeRole WHERE EmployeeNumber=@EmployeeNumber", connection);
            command.Parameters.AddWithValue("@EmployeeNumber", employeeId);
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                employeeRole = new EmployeeRole
                {
                    EmployeeRoleID = Convert.ToInt32(reader["EmployeeRoleID"]),
                    EmployeeNumber = (reader["EmployeeID"]).ToString()!,
                    RoleID = Convert.ToInt32(reader["EmployeeNumber"]),
                    Date = Convert.ToDateTime(reader["AssignedDate"])
                };
            }
            if (employeeRole == null)
            {
                throw new Exception("No employee role found");

            }
            return employeeRole;

        } 
        public void Update(string employeeNumber, int roleId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
       
            string query = @"
                UPDATE EmployeeRole
                SET RoleID = @RoleID
                WHERE EmployeeNumber = @EmployeeNumber";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);
            command.Parameters.AddWithValue("@RoleID", roleId);
            connection.Open();
            command.ExecuteNonQuery();
        }
        public bool Delete(string employeeNumber)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            string query = @"
            DELETE FROM EmployeeRole
            WHERE EmployeeNumber = @EmployeeNumber";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);
            connection.Open();
            int result=command.ExecuteNonQuery();
            return result > 0;

        }
    }
}