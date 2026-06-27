using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int PassengerId { get; set; }

        public int FlightId { get; set; }

        public string SeatNumber { get; set; }

        public string BookingDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; }
    }
}
