using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task06.Models;

namespace Task06.DAL
{
    internal class UserDAL
    {
        DbConnection db = new DbConnection();

        //CRUD

        //LOGIN
        public User Login(string username, string password)
        {
            User u = null;

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT * FROM [User] 
                             WHERE UserName=@UserName AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserName", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    u = new User()
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        FullName = reader["FullName"].ToString(),
                        UserName = reader["UserName"].ToString()
                    };
                }
            }
            return u;
        }
        // ---------------------------------------------------------
        // 2. CREATE (Insert)
        // ---------------------------------------------------------
        public bool Create(User user)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"INSERT INTO [User] (FullName, UserName, Password) 
                                 VALUES (@FullName, @UserName, @Password)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", user.FullName);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@Password", user.Password);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // ---------------------------------------------------------
        // 3. READ / FIND (ById, ByUsername, GetAll)
        // ---------------------------------------------------------
        public User FindById(int userId)
        {
            User user = null;

            using (SqlConnection con = db.GetConnection())
            {
                // Added Password to SELECT
                string query = @"SELECT UserId, FullName, UserName, Password 
                         FROM [User] 
                         WHERE UserId = @UserId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = MapUserFromReader(reader);
                    }
                }
            }
            return user;
        }

        public List<User> GetAll()
        {
            List<User> userList = new List<User>();

            using (SqlConnection con = db.GetConnection())
            {
                // Added Password to SELECT
                string query = @"SELECT UserId, FullName, UserName, Password FROM [User]";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        userList.Add(MapUserFromReader(reader));
                    }
                }
            }
            return userList;
        }

        // ---------------------------------------------------------
        // 4. UPDATE
        // ---------------------------------------------------------
        public bool Update(User user)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"UPDATE [User] 
                                 SET FullName = @FullName, 
                                     UserName = @UserName 
                                 WHERE UserId = @UserId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", user.UserId);
                cmd.Parameters.AddWithValue("@FullName", user.FullName);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // ---------------------------------------------------------
        // 5. DELETE
        // ---------------------------------------------------------
        public bool Delete(int userId)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"DELETE FROM [User] WHERE UserId = @UserId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // ---------------------------------------------------------
        // HELPER METHOD (Avoids repeating reader mapping code)
        // ---------------------------------------------------------
        private User MapUserFromReader(SqlDataReader reader)
        {
            return new User()
            {
                UserId = Convert.ToInt32(reader["UserId"]),
                FullName = reader["FullName"].ToString(),
                UserName = reader["UserName"].ToString(),
                Password = reader["Password"] != DBNull.Value ? reader["Password"].ToString() : ""
            };
        }
    }
}
    

