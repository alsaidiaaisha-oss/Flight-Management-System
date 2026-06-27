using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System.Models
{
    public class Aircraft
    {
        public int AircraftId { get; set; }
        public string Model { get; set; }
        public int TotalSeats { get; set; }
        public bool IsOperational { get; set; }
    }
}
