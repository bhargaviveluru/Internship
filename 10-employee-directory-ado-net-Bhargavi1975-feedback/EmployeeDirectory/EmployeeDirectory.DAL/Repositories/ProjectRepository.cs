using EmployeeDirectory.DAL.Interfaces;
namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlProjectRepositoryRepository : IProjectRepository
    {
        private readonly string _connectionString;
        public SqlProjectRepositoryRepository(IConfiguration configuration)
        {
            _connectionString = _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        public void Add(Project project)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Project(ProjectName) VALUES(@ProjectName)", connection);
            command.Parameters.AddWithValue("@ProjectName", project.ProjectName);
            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
        }

        public List<Project> GetAll()
        {
            List<Project> projects = new List<Project>();
            SqlConnection connection = new SqlConnection(_connectionString);
            SqlCommand command = new SqlCommand("SELECT ProjectID,ProjectName FROM Project", connection);
            connection.Open();
            SqlDataReader reader=command.ExecuteReader();
            while(reader.Read()) 
            {
                Project project = new Project
                {
                    ProjectID = Convert.ToInt32(reader["ProjectID"]),
                    ProjectName = reader["ProjectName"].ToString()!
                };
                projects.Add(project);

            }
            connection .Close();
            return projects;

        }
        public Project? GetByName(string projectName)
        {
            using SqlConnection con = new SqlConnection(_connectionString);

            string query = @"SELECT ProjectID, ProjectName
                             FROM Project
                             WHERE ProjectName = @ProjectName";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ProjectName", projectName);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Project project = new Project
                {

                    ProjectID = Convert.ToInt32(reader["ProjectID"]),
                    ProjectName = reader["ProjectName"].ToString()!
                };
                return project;
            }

            return null;
        }



    }
}
