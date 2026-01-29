using System.Data;
using Microsoft.Data.SqlClient;
using ConsoleAppAirlineManagementSystem.Models;

namespace ConsoleAppAirlineManagementSystem.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly string _conn =
            "Server=DESKTOP-RP0JH7B\\SQLEXPRESS;Database=AirlineDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public AdminModel Login(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            {
                SqlCommand cmd = new SqlCommand("sp_AdminLogin", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                var dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new AdminModel
                    {
                        AdminId = (int)dr["AdminId"],
                        Username = dr["Username"].ToString(),
                        Password = dr["Password"].ToString()
                    };
                }
            }
            return null;
        }
    }
}
