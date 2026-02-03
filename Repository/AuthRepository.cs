using Microsoft.Data.SqlClient;
using ProductCategoryAPI.ModelDTO;
using System.Data;
using ProductCategoryAPI.Models;
using Microsoft.Identity.Client;
using System.Reflection.PortableExecutable;

namespace ProductCategoryAPI.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IConfiguration _config;

        private readonly string _connectionString;

        public AuthRepository(IConfiguration config)
        {
            _config = config;
            _connectionString = config.GetConnectionString("DbConnection");
        }

        public async Task<int> Singup(User user)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_insertUser", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userName", user.UserName);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role ?? "User"); // ✅ default User

                await con.OpenAsync();
                return await cmd.ExecuteNonQueryAsync(); //1 = sussecc//

            }



        }
        public async Task<User?> Login(string email, string password)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_login", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                await con.OpenAsync();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new User
                    {
                        UserId = (int)reader["UserId"],
                        UserName = reader["Username"].ToString(),
                        Email = reader["Email"].ToString(),
                        Role = reader["Role"].ToString()
                    };
                }
                return null;
            }




        }


        // Update user



       


       


       

    }

}




    






