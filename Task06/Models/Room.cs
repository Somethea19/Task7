using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task06.Models
{
    internal class Room
    {
        public int RoomID { get; set; }

        public string RoomNumber { get; set; }
        public double Price {  get; set; }
        public string Description { get; set; }

        public string RoomInfo {
            get { return RoomNumber + "-" + Price; }
        }
    }
}
