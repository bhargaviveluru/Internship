using EmployeeDirectory.DAL.Interfaces;


namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlRoleRepository : IRoleRepository
    {
        private readonly string _connectionString;

        public SqlRoleRepository(IConfiguration configuration)
        {
            _connectionString = _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }
        public void Add(Role role)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"INSERT INTO Role
                             (RoleName, LocationDepartmentID)
                             VALUES
                             (@RoleName, @LocationDepartmentID)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@RoleName", role.RoleName);
            command.Parameters.AddWithValue("@LocationDepartmentID", role.LocationDepartmentID);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Role> GetAll()
        {
            List<Role> roles = new List<Role>();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = "SELECT * FROM Role";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Role role = new Role 
                {

                    RoleID = Convert.ToInt32(reader["RoleID"]),
                    RoleName = reader["RoleName"].ToString()!,
                    LocationDepartmentID = Convert.ToInt32(reader["LocationDepartmentID"])
                };

                roles.Add(role);
            }

            return roles;
        }

        public bool RoleExists(string roleName, int locationDepartmentId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"SELECT COUNT(*)
                             FROM Role
                             WHERE RoleName = @RoleName
                             AND LocationDepartmentID = @LocationDepartmentID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@RoleName", roleName);
            command.Parameters.AddWithValue("@LocationDepartmentID", locationDepartmentId);

            connection.Open();

            int count = (int)command.ExecuteScalar();

            return count > 0;
        }
        public List<RoleDisplayDto> GetRolesDisplay()
        {
            List<RoleDisplayDto> roles = new List<RoleDisplayDto>();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
            SELECT
                r.RoleName,
                l.LocationName,
                d.DepartmentName
            FROM Role r
            INNER JOIN LocationDepartment ld
                ON r.LocationDepartmentID = ld.LocationDepartmentID
            INNER JOIN Location l
                ON ld.LocationID = l.LocationID
            INNER JOIN Department d
                ON ld.DepartmentID = d.DepartmentID";

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    RoleDisplayDto role = new RoleDisplayDto
                    {
                        RoleName = reader["RoleName"].ToString()!,
                        LocationName = reader["LocationName"].ToString()!,
                        DepartmentName = reader["DepartmentName"].ToString()!
                    };

                    roles.Add(role);
                }

                reader.Close();
            

            return roles;
        }


    }
}
