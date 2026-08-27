using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.DAL.Repositories
{
    public class SqlEmployeeRepository : IEmployeeRepository

    {
        private readonly string _connectionString;

        public SqlEmployeeRepository(IConfiguration configuration)
        {
            _connectionString =configuration.GetConnectionString("DefaultConnection") !;
        }

        public void Add(Employee employee)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
           
                string query = @"
                    INSERT INTO Employee
                    (
                        EmployeeNumber,
                        FirstName,
                        LastName,
                        DOB,
                        Email,
                        MobileNumber,
                        JoiningDate,
                        ManagerID
                    )
                    VALUES
                    (
                        @EmployeeNumber,
                        @FirstName,
                        @LastName,
                        @DOB,
                        @Email,
                        @MobileNumber,
                        @JoiningDate,
                        @ManagerID
                    );";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeNumber", employee.EmployeeNumber);

                command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                command.Parameters.AddWithValue("@LastName", employee.LastName);
                command.Parameters.AddWithValue("@DOB", employee.DOB);
                command.Parameters.AddWithValue("@Email", employee.Email);
                command.Parameters.AddWithValue("@MobileNumber", employee.MobileNumber);
                command.Parameters.AddWithValue("@JoiningDate", employee.JoiningDate);

                if (!string.IsNullOrEmpty(employee.ManagerID))
                {
                    command.Parameters.AddWithValue("@ManagerID", employee.ManagerID);
                }
                else
                {
                    command.Parameters.AddWithValue("@ManagerID", DBNull.Value);
                }

                connection.Open();
                command.ExecuteNonQuery();
            }
        

        public bool EmailExists(string email)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            
                string query = "SELECT COUNT(*) FROM Employee WHERE Email = @Email";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", email);

                connection.Open();

                int count = (int)command.ExecuteScalar();

                return count > 0;
            
        }

        public List<Employee> GetAll()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Employee";

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Employee employee = new Employee
                    {
                        EmployeeNumber = (reader["EmployeeNumber"]).ToString()!,
                        FirstName = reader["FirstName"].ToString()!,
                        LastName = reader["LastName"].ToString()!,
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Email = reader["Email"].ToString()!,
                        MobileNumber = reader["MobileNumber"].ToString()!,
                        JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                        ManagerID = reader["ManagerID"] == DBNull.Value ? null : reader["ManagerID"].ToString()
                    };

                    employees.Add(employee);
                }

            
            }

            return employees;
        }

        public Employee GetById(string employeeId)
        {
            Employee? employee = null;
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            SqlCommand cmd = new SqlCommand("Select * from Employee where EmployeeNumber=@EmployeeNumber", connection);
            cmd.Parameters.AddWithValue("@EmployeeNumber", employeeId);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                employee = new Employee
                {
                    EmployeeNumber = (reader["EmployeeNumber"]).ToString()!,
                    FirstName = reader["FirstName"].ToString()!,
                    LastName = reader["LastName"].ToString()!,
                    DOB = Convert.ToDateTime(reader["DOB"]),
                    Email = reader["Email"].ToString()!,
                    MobileNumber = reader["MobileNumber"].ToString()!,
                    JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                    ManagerID = reader["ManagerID"] == DBNull.Value ? null : reader["ManagerID"].ToString()

                };

            }
            if (employee==null)
            {
                throw new Exception("Employee not found");
            }
          
            return employee;

        }

        public void Update(Employee employee)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
            UPDATE Employee
            SET
                FirstName = @FirstName,
                LastName = @LastName,
                DOB = @DOB,
                Email = @Email,
                MobileNumber = @MobileNumber,
                JoiningDate = @JoiningDate,
                ManagerID = @ManagerID
            WHERE EmployeeNumber = @EmployeeNumber";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EmployeeNumber", employee.EmployeeNumber);
            command.Parameters.AddWithValue("@FirstName", employee.FirstName);
            command.Parameters.AddWithValue("@LastName", employee.LastName);
            command.Parameters.AddWithValue("@DOB", employee.DOB);
            command.Parameters.AddWithValue("@Email", employee.Email);
            command.Parameters.AddWithValue("@MobileNumber", employee.MobileNumber);
            command.Parameters.AddWithValue("@JoiningDate", employee.JoiningDate);

            if (string.IsNullOrWhiteSpace(employee.ManagerID))
            {
                command.Parameters.AddWithValue("@ManagerID", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@ManagerID", employee.ManagerID);
            }

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void UpdateEmployeeManager(string employeeNumber, string? managerId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
         
            string query = @"
            UPDATE Employee
            SET ManagerID = @ManagerID
            WHERE EmployeeNumber = @EmployeeNumber";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);
            command.Parameters.AddWithValue("@ManagerID",
            string.IsNullOrEmpty(managerId) ? DBNull.Value : managerId);
            connection.Open();
            command.ExecuteNonQuery();
        }



        public EmployeeDetailsDto? GetEmployeeDetailsById(string employeeId)
        {
            EmployeeDetailsDto? employee = null;
            using SqlConnection connection = new SqlConnection(_connectionString);
            
                string query = @"
                        SELECT
                    e.EmployeeNumber,
                    e.FirstName,
                    e.LastName,
                    e.DOB,
                    e.Email,
                    e.MobileNumber,
                    e.JoiningDate,
                    e.ManagerID,
 
                    l.LocationName,
                    d.DepartmentName,
                    r.RoleName,
                    p.ProjectName,
 
                    ld.LocationDepartmentID,
                    ld.DepartmentID,
                    er.RoleID,
                    ep.ProjectID

                FROM Employee e
                LEFT JOIN EmployeeRole er
                    ON e.EmployeeNumber = er.EmployeeNumber


                LEFT JOIN Role r
                    ON er.RoleID = r.RoleID


                LEFT JOIN LocationDepartment ld
                    ON r.LocationDepartmentID = ld.LocationDepartmentID


                LEFT JOIN Location l
                    ON ld.LocationID = l.LocationID


                LEFT JOIN Department d
                    ON ld.DepartmentID = d.DepartmentID


                LEFT JOIN EmployeeProject ep
                    ON e.EmployeeNumber = ep.EmployeeNumber


                LEFT JOIN Project p
                    ON ep.ProjectID = p.ProjectID


                WHERE e.EmployeeNumber = @EmployeeNumber";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@EmployeeNumber", employeeId);
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    employee = new EmployeeDetailsDto
                    {
                        EmployeeNumber = reader["EmployeeNumber"].ToString()!,
                        FirstName = reader["FirstName"].ToString()!,
                        LastName = reader["LastName"].ToString()!,
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Email = reader["Email"].ToString()!,
                        MobileNumber = reader["MobileNumber"].ToString()!,
                        JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                        ManagerID = reader["ManagerID"] == DBNull.Value
                                        ? null
                                        : reader["ManagerID"].ToString(),
                        Location = reader["LocationName"] == DBNull.Value
                                        ? "N/A"
                                        : reader["LocationName"].ToString()!,
                        Department = reader["DepartmentName"] == DBNull.Value
                                        ? "N/A"
                                        : reader["DepartmentName"].ToString()!,
                        Role = reader["RoleName"] == DBNull.Value
                                        ? "N/A"
                                        : reader["RoleName"].ToString()!,
                        Project = reader["ProjectName"] == DBNull.Value
                                        ? "N/A"
                                        : reader["ProjectName"].ToString()!,
                                                            LocationDepartmentID = reader["LocationDepartmentID"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["LocationDepartmentID"]),

                                                            DepartmentID = reader["DepartmentID"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["DepartmentID"]),

                                                            RoleID = reader["RoleID"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["RoleID"]),

                                                            ProjectID = reader["ProjectID"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["ProjectID"]),
                    };
                                                    
                }

           
            return employee;
        }
        public bool DeleteEmployee(string employeeNumber)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

         
            string updateQuery = @"
                UPDATE Employee
                SET ManagerID = NULL
                WHERE ManagerID = @EmployeeNumber";

            using SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
            updateCommand.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);
            updateCommand.ExecuteNonQuery();

  
            string deleteQuery = @"
                DELETE FROM Employee
                WHERE EmployeeNumber = @EmployeeNumber";

            using SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection);
            deleteCommand.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);

            return deleteCommand.ExecuteNonQuery() > 0;
        }




    }
}