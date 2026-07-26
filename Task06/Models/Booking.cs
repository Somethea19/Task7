using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task06.Models
{
    internal class Booking
    {
        public int BookingID { get; set; }

        public Customer Customer { get; set; }   // Aggregation
        public Room Room { get; set; }           // Aggregation

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
    }
}
