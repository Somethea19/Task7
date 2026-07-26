using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task06.Models;

namespace Task06.DAL
{
    internal class PaymentDAL
    {
        DbConnection db = new DbConnection();
        public bool Create(Payment payment)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"INSERT INTO Payment (BookingID, Amount, PaymentDate, PaymentMethod) 
                                 VALUES (@BookingID, @Amount, @PaymentDate, @PaymentMethod)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookingID", payment.BookingID);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        public Payment FindById(int paymentId)
        {
            Payment p = null;

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT PaymentID, BookingID, Amount, PaymentDate, PaymentMethod 
                                 FROM Payment 
                                 WHERE PaymentID = @PaymentID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PaymentID", paymentId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        p = MapPaymentFromReader(reader);
                    }
                }
            }
            return p;
        }
        public List<Payment> GetAll()
        {
            List<Payment> list = new List<Payment>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT PaymentID, BookingID, Amount, PaymentDate, PaymentMethod FROM Payment";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapPaymentFromReader(reader));
                    }
                }
            }
            return list;
        }
        public bool Update(Payment payment)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"UPDATE Payment 
                                 SET BookingID = @BookingID, 
                                     Amount = @Amount, 
                                     PaymentDate = @PaymentDate, 
                                     PaymentMethod = @PaymentMethod 
                                 WHERE PaymentID = @PaymentID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PaymentID", payment.PaymentID);
                cmd.Parameters.AddWithValue("@BookingID", payment.BookingID);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        public bool Delete(int paymentId)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"DELETE FROM Payment WHERE PaymentID = @PaymentID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PaymentID", paymentId);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        private Payment MapPaymentFromReader(SqlDataReader reader)
        {
            return new Payment()
            {
                PaymentID = Convert.ToInt32(reader["PaymentID"]),
                BookingID = Convert.ToInt32(reader["BookingID"]),
                Amount = Convert.ToDecimal(reader["Amount"]),
                PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                PaymentMethod = reader["PaymentMethod"].ToString()
            };
        }

    }
}
