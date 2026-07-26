using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task06.Models;

namespace Task06.DAL
{
    internal class CustomerDAL
    {
        DbConnection db = new DbConnection();

        // CREATE
        public void AddCustomer(Customer c)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "INSERT INTO Customer (Name, Phone) VALUES (@Name, @Phone)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", c.Name);
                cmd.Parameters.AddWithValue("@Phone", c.Phone);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // READ
        public List<Customer> GetCustomers()
        {
            List<Customer> list = new List<Customer>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT * FROM Customer";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Customer c = new Customer()
                    {
                        CustomerID = Convert.ToInt32(reader["CustomerID"]),
                        Name = reader["Name"].ToString(),
                        Phone = reader["Phone"].ToString()
                    };
                    list.Add(c);
                }
            }
            return list;
        }

        // GetByID
        public Customer GetByID(int id)
        {  
            Customer customer = null;
            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT * FROM Customer WHERE CustomerID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Customer c = new Customer()
                    {
                        CustomerID = Convert.ToInt32(reader["CustomerID"]),
                        Name = reader["Name"].ToString(),
                        Phone = reader["Phone"].ToString()
                    };
                    customer = c;
                }
            }
            return customer;
        }

        // UPDATE
        public void UpdateCustomer(Customer c)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "UPDATE Customer SET Name=@Name, Phone=@Phone WHERE CustomerID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", c.Name);
                cmd.Parameters.AddWithValue("@Phone", c.Phone);
                cmd.Parameters.AddWithValue("@ID", c.CustomerID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE
        public void DeleteCustomer(int id)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "DELETE FROM Customer WHERE CustomerID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //SearchByName
        public List<Customer> SearchByName(string name)
        {
            List<Customer> list = new List<Customer>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT * FROM Customer WHERE Name LIKE @Name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", "%" + name + "%");

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Customer()
                    {
                        CustomerID = Convert.ToInt32(reader["CustomerID"]),
                        Name = reader["Name"].ToString(),
                        Phone = reader["Phone"].ToString()
                    });
                }
            }
            return list;
        }
    }
}
