using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlLocationRepository : ILocationRepository
    {
        private readonly string _connectionString;

        public SqlLocationRepository(IConfiguration configuration)
        {
            _connectionString = _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        public void Add(Location location)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"INSERT INTO Location(LocationName)
                             VALUES(@LocationName)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationName", location.LocationName);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public List<Location> GetAll()
        {
            List<Location> locations = new List<Location>();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = "SELECT * FROM Location";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Location location = new Location
                {
                    LocationID = Convert.ToInt32(reader["LocationID"]),
                    LocationName = reader["LocationName"].ToString()!
                };
             

                locations.Add(location);
            }

            return locations;
        }
        public bool LocationExists(string locationName)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"SELECT COUNT(*)
                             FROM Location
                             WHERE LocationName = @LocationName";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationName", locationName);

            connection.Open();

            int count = (int)command.ExecuteScalar();

            return count > 0;
        }

        public Location? GetByName(string locationName)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            string query = @"SELECT LocationID, LocationName
                     FROM Location
                     WHERE LocationName = @LocationName";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocationName", locationName);
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Location location = new Location
                {
                    LocationID = Convert.ToInt32(reader["LocationID"]),
                    LocationName = reader["LocationName"].ToString()!
                };
                return location;
            }
            return null;
        }

    }
}
