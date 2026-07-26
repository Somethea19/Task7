using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task06.Models;

namespace Task06.DAL
{
    internal class BookingDAL
    {
        DbConnection db = new DbConnection();


        //-----------------READ--------------------------
        public List<Booking> GetBookings()
        {
            List<Booking> list = new List<Booking>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = "select * from VBooking";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Booking b = new Booking()
                    {
                        BookingID = Convert.ToInt32(reader["BookingID"]),

                        Customer = new Customer()
                        {
                            CustomerID = Convert.ToInt32(reader["CustomerID"]),
                            Name = reader["Name"].ToString(),
                            Phone = reader["Phone"].ToString()
                        },

                        Room = new Room()
                        {
                            RoomID = Convert.ToInt32(reader["RoomID"]),
                            RoomNumber = reader["RoomNumber"].ToString(),
                            Price = Convert.ToDouble(reader["Price"]),
                            Description = reader["Description"].ToString()
                        },

                        CheckIn = Convert.ToDateTime(reader["CheckIn"]),
                        CheckOut = Convert.ToDateTime(reader["CheckOut"])
                    };

                    list.Add(b);
                }
            }
            return list;
        }

        //-------------------CREATE------------------------
        public void AddBooking(Booking b)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"INSERT INTO Booking 
                        (CustomerID, RoomID, CheckIn, CheckOut) 
                        VALUES (@CustomerID, @RoomID, @CheckIn, @CheckOut)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerID", b.Customer.CustomerID);
                cmd.Parameters.AddWithValue("@RoomID", b.Room.RoomID);
                cmd.Parameters.AddWithValue("@CheckIn", b.CheckIn);
                cmd.Parameters.AddWithValue("@CheckOut", b.CheckOut);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //-----------------UPDATE----------------
        public void UpdateBooking(Booking b)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"UPDATE Booking 
                                SET CustomerID=@CustomerID, RoomID=@RoomID,
                                    CheckIn=@CheckIn, CheckOut=@CheckOut
                                WHERE BookingID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", b.Customer.CustomerID);
                cmd.Parameters.AddWithValue("@RoomID", b.Room.RoomID);
                cmd.Parameters.AddWithValue("@CheckIn", b.CheckIn);
                cmd.Parameters.AddWithValue("@CheckOut", b.CheckOut);
                cmd.Parameters.AddWithValue("@ID", b.BookingID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //----------DELETE------------------
        public void DeleteBooking(int id)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "DELETE FROM Booking WHERE BookingID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //-----------Search----------------
        public List<Booking> SearchBooking(int field, string search)
        {
            List<Booking> list = new List<Booking>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT * FROM VBooking ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                switch (field)
                {
                    case 1: 
                        if (int.TryParse(search, out int id))
                        {
                            query += " Where BookingID = @id";
                            cmd.Parameters.AddWithValue("@id", id);
                        }
                        else
                        {
                            return list; 
                        }
                        break;

                    case 2: 
                        query += " Where Name LIKE @name";
                        cmd.Parameters.AddWithValue("@name", "%" + search + "%");
                        break;


                    case 3: 
                        if (DateTime.TryParse(search, out DateTime date))
                        {
                            query += " Where CAST(CheckIn AS DATE) = @date";
                            cmd.Parameters.AddWithValue("@date", date.Date);
                        }
                        else
                        {
                            return list; 
                        }
                        break;
                }

                cmd.CommandText = query;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Booking b = new Booking()
                    {
                        BookingID = Convert.ToInt32(reader["BookingID"]),

                        Customer = new Customer()
                        {
                            CustomerID = Convert.ToInt32(reader["CustomerID"]),
                            Name = reader["Name"].ToString(),
                            Phone = reader["Phone"].ToString()
                        },

                        Room = new Room()
                        {
                            RoomID = Convert.ToInt32(reader["RoomID"]),
                            RoomNumber = reader["RoomNumber"].ToString(),
                            Price = Convert.ToDouble(reader["Price"]),
                            Description = reader["Description"].ToString()
                        },

                        CheckIn = Convert.ToDateTime(reader["CheckIn"]),
                        CheckOut = Convert.ToDateTime(reader["CheckOut"])
                    };

                    list.Add(b);
                }
            }
            return list;
        }
        //------------Sort--------------
        public List<Booking> SortBooking(int field)
        {
            List<Booking> list = new List<Booking>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT * FROM VBooking";

                switch (field)
                {
                    case 1: query += " ORDER BY BookingID ASC"; break;
                    case 2: query += " ORDER BY Name ASC"; break;
                    case 3: query += " ORDER BY CheckIn ASC"; break;
                }

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Booking b = new Booking()
                    {
                        BookingID = Convert.ToInt32(reader["BookingID"]),

                        Customer = new Customer()
                        {
                            CustomerID = Convert.ToInt32(reader["CustomerID"]),
                            Name = reader["Name"].ToString(),
                            Phone = reader["Phone"].ToString()
                        },

                        Room = new Room()
                        {
                            RoomID = Convert.ToInt32(reader["RoomID"]),
                            RoomNumber = reader["RoomNumber"].ToString(),
                            Price = Convert.ToDouble(reader["Price"]),
                            Description = reader["Description"].ToString()
                        },

                        CheckIn = Convert.ToDateTime(reader["CheckIn"]),
                        CheckOut = Convert.ToDateTime(reader["CheckOut"])
                    };

                    list.Add(b);
                }
            }

            return list;
        }
    }
}
