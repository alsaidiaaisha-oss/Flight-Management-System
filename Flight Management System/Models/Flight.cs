using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System.Models
{
    public class Flight
    {
        public int FlightId { get; set; }

        public string FlightCode { get; set; }

        public int AircraftId { get; set; }

        public int PilotId { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public string DepartureDate { get; set; }

        public string DepartureTime { get; set; }
        public int FlightDuration { get; set; }


        public decimal TicketPrice { get; set; }

        public int AvailableSeats { get; set; }

        public string Status { get; set; }
    }
}
