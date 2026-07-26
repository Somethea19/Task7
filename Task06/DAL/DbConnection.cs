using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task06.DAL
{
    internal class DbConnection
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS;Database=HotelSystem;User=sa;Password=123";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
