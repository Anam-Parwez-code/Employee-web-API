using System.Data;
using Microsoft.Data.SqlClient;
using EmployeeWebApi.Models;

namespace EmployeeWebApi.DAL
{
    public class MyAppDbContext
    {
        private readonly string _connectionString;

        // Constructor: Yeh humne jo appsettings.json mein 'dbcs' banaya tha, usko load karega
        public MyAppDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("dbcs")!;
        }

        // Method: Jo database mein Employee insert karega
        public bool InsertEmployee(Employee emp)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Stored Procedure ke parameters jo SQL mein diye the
                    cmd.Parameters.AddWithValue("@EmpName", emp.EmpName);
                    cmd.Parameters.AddWithValue("@EmpEmail", emp.Email);
                    cmd.Parameters.AddWithValue("@Age", emp.Age);
                    
                    cmd.Parameters.AddWithValue("@EmpDepartment", emp.Department);
                    cmd.Parameters.AddWithValue("@EmpSalary", emp.Salary);
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    
                    // Agar 1 ya usse zyada row affect hui, toh matlab data save ho gaya (true)
                    return rowsAffected > 0;
                }
            }
        }
    }
}