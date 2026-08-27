using EmployeeDirectory.DAL.Interfaces;
namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlLocationDepartmentRepository : ILocationDepartmentRepository
    {
        private readonly string _connectionString;
        public SqlLocationDepartmentRepository(IConfiguration configuration)
        {
            _connectionString = _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }
        public void Add(LocationDepartment locationDepartment)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = @"INSERT INTO LocationDepartment(LocationID, DepartmentID)
                             VALUES(@LocationID, @DepartmentID)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationID", locationDepartment.LocationID);
            command.Parameters.AddWithValue("@DepartmentID", locationDepartment.DepartmentID);
            command.ExecuteNonQuery();
        }
        public bool LocationDepartmentExists(int locationId, int departmentId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
       
            string query = @"SELECT COUNT(*)
                             FROM LocationDepartment
                             WHERE LocationID=@LocationID
                             AND DepartmentID=@DepartmentID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationID", locationId);
            command.Parameters.AddWithValue("@DepartmentID", departmentId);
            connection.Open();
            int count = (int)command.ExecuteScalar();

            return count > 0;
        }

        public List<Department> GetDepartmentsByLocation(int locationId)
        {
            List<Department> departments = new List<Department>();

            using SqlConnection connection = new SqlConnection(_connectionString);
          
            string query = @"
                SELECT d.DepartmentID,
                       d.DepartmentName
                FROM Department d
                INNER JOIN LocationDepartment ld
                ON d.DepartmentID = ld.DepartmentID
                WHERE ld.LocationID = @LocationID";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocationID", locationId);
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Department department = new Department();

                department.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                department.DepartmentName = reader["DepartmentName"].ToString()!;

                departments.Add(department);
            }

            return departments;
        }
        public LocationDepartment? Get(int locationId, int departmentId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"SELECT LocationDepartmentID,
                            LocationID,
                            DepartmentID
                     FROM LocationDepartment
                     WHERE LocationID = @LocationID
                     AND DepartmentID = @DepartmentID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationID", locationId);
            command.Parameters.AddWithValue("@DepartmentID", departmentId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new LocationDepartment
                {
                    LocationDepartmentID = Convert.ToInt32(reader["LocationDepartmentID"]),
                    LocationID = Convert.ToInt32(reader["LocationID"]),
                    DepartmentID = Convert.ToInt32(reader["DepartmentID"])
                };
            }

            return null;
        }

    }
}
