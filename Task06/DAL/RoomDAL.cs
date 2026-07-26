using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task06.Models;

namespace Task06.DAL
{
    internal class RoomDAL
    {
        DbConnection db = new DbConnection();

        // CREATE
        public void AddRoom(Room r)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "INSERT INTO Room (RoomNumber, Price, Description) VALUES (@RoomNumber, @Price, @Description)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RoomNumber", r.RoomNumber);
                cmd.Parameters.AddWithValue("@Price", r.Price);
                cmd.Parameters.AddWithValue("@Description", r.Description);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // READ
        public List<Room> GetRooms()
        {
            List<Room> list = new List<Room>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT * FROM Room";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Room()
                    {
                        RoomID = Convert.ToInt32(reader["RoomID"]),
                        RoomNumber = reader["RoomNumber"].ToString(),
                        Price = Convert.ToDouble(reader["Price"]),
                        Description = reader["Description"].ToString()
                    });
                }
            }
            return list;
        }

        // Get By ID
        public Room GetByID(int id)
        {
            Room room = null;

            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT * FROM Room WHERE RoomID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    room = new Room()
                    {
                        RoomID = Convert.ToInt32(reader["RoomID"]),
                        RoomNumber = reader["RoomNumber"].ToString(),
                        Price = Convert.ToDouble(reader["Price"]),
                        Description = reader["Description"].ToString()
                    };
                }
            }
            return room;
        }

        // UPDATE
        public void UpdateRoom(Room r)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "UPDATE Room SET RoomNumber=@RoomNumber, Price=@Price, Description=@Description WHERE RoomID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RoomNumber", r.RoomNumber);
                cmd.Parameters.AddWithValue("@Price", r.Price);
                cmd.Parameters.AddWithValue("@Description", r.Description);
                cmd.Parameters.AddWithValue("@ID", r.RoomID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE
        public void DeleteRoom(int id)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "DELETE FROM Room WHERE RoomID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
