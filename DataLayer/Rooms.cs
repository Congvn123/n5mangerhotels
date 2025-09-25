using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class Rooms
    {
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }
        public string Type { get; set; }
        public int Floor { get; set; }
        public int Capacity { get; set; }
        public RoomStatus Status { get; set; }
        public DateTime? DateCreate { get; set; }
        public decimal Price { get; set; }

        public RoomHistory CurrentHistory { get; set; }
    }
    public enum RoomStatus
    {
        Empty = 0,       
        Booked = 1,      
        Occupied = 2
    }

}
