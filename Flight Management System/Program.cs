using Flight_Management_System.Models;
using System.Numerics;

namespace Flight_Management_System
{
    public class Program
    {


        // Context = مخزن النظام
        // FlightContext = الكلاس الذي يحتوي على جميع القوائم
        // new FlightContext = إنشاء المخزن
       
        // new List<Passenger>() = إنشاء قائمة فارغة للمسافرين



        // متغير عام وثابت يحتوي على بيانات النظام كلها
        public static FlightContext Context = new FlightContext
        {
            // قائمة فارغة للمسافرين
            Passengers = new List<Passenger>(),

            // قائمة فارغة للطيارين
            Pilots = new List<Pilot>(),

            // قائمة فارغة للطائرات
            Aircrafts = new List<Aircraft>(),

            // قائمة فارغة للرحلات
            Flights = new List<Flight>(),

            // قائمة فارغة للحجوزات
            Bookings = new List<Booking>()
        };
        
        
        // Register a new passenger and save it in Context.Passengers
        // PassportNumber must be unique
        // Show assigned Passenger ID after successful registration
        public static void RegisterPassenger()
        {
            Console.WriteLine("\n=== Register New  Passenger  ===");

            Console.Write("Enter Passenger name: ");
            string name = Console.ReadLine();


            Console.Write("Enter Passenger gender (Male/Female): ");
            string gender = Console.ReadLine();

            Console.Write("Enter Passenger phone: ");
            string phone = Console.ReadLine();

            Console.Write("Enter Passenger email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Passport Number: ");
            string passportNumber = Console.ReadLine();

            Console.Write("Enter Nationality: ");
            string nationality = Console.ReadLine();



            int passengerId = Context.Passengers.Count + 1;

            if (Context.Passengers.Any(p => p.PassportNumber == passportNumber))
            {
                Console.WriteLine("Passport Number already exists.");
                return;
            }

            Context.Passengers.Add(

                new Passenger
                {
                    PassengerId = passengerId,
                    PassengerName = name,
                    PassengerGender = gender,
                    PassengerEmail = email,
                    PassengerPhone = phone,
                    PassportNumber = passportNumber,
                    Nationality = nationality


                }

                );
          

            Console.WriteLine($"Passenger registered successfully.. Assigned ID: {passengerId}");
        }


        // ─────────────────────────────────────────────────────────────────────
        // EASY 02 — Add an Aircraft
        // Add a new aircraft to the system
        // Aircraft starts as operational (IsOperational = true)
        // Show assigned Aircraft ID
        // ─────────────────────────────────────────────────────────────────────
        public static void AddAircraft()
        {
            Console.WriteLine("\n=== Add New Aircraft ===");

            Console.Write("Enter Aircraft Model: ");
            string model = Console.ReadLine();

            Console.Write("Enter Total Seats: ");
            int totalSeats = int.Parse(Console.ReadLine());

        

            int aircraftId = Context.Aircrafts.Count + 1;

            Context.Aircrafts.Add(new Aircraft
            {
                AircraftId = aircraftId,
                Model = model,
                TotalSeats = totalSeats,
                IsOperational = true

            });

            Console.WriteLine($"Aircraft added successfully. Assigned ID: {aircraftId}");
        }
        // ─────────────────────────────────────────────────────────────────────
        // EASY 03 — Register a Pilot
        // Register a new pilot
        // Pilot starts as available
        // FlightHours starts at 0
        // Show assigned Pilot ID
        // ─────────────────────────────────────────────────────────────────────
        public static void RegisterPilot()
        {
            Console.WriteLine("\n=== Register New  Pilot  ===");

            Console.Write("Enter  Pilot name: ");
            string name = Console.ReadLine();

            Console.Write("Enter  Pilot phone: ");
            string phone = Console.ReadLine();

            Console.Write("Enter License Number: ");
            string licenseNumber = Console.ReadLine();


            int pilotId = Context.Pilots.Count + 1;


            if (Context.Pilots.Any(p => p.LicenseNumber == licenseNumber))
            {
                Console.WriteLine("License Number already exists.");
                return;
            }

            Context.Pilots.Add(

                new Pilot
                {
                    PilotId = pilotId,
                    PilotName = name,
                    PilotPhone = phone,
                    LicenseNumber = licenseNumber,
                    FlightHours = 0,
                    IsAvailable = true

                }

                );


            Console.WriteLine($"Pilot registered successfully.. Assigned ID: {pilotId}");
        }

        // ─────────────────────────────────────────────────────────────────────
        // EASY 04 — View All Flights
        // ─────────────────────────────────────────────────────────────────────
        public static void ViewAllFlights()
        {
            Console.WriteLine("\n=== All Registered Flights ===");

            foreach (Flight f in Context.Flights)
            {
                Console.WriteLine($"Code: {f.FlightCode} | " + $"Origin: {f.Origin}" +
                $" | " + $"Destination: {f.Destination} | " +
                $"Date: {f.DepartureDate} | " + $"Time: {f.DepartureTime} " +
                 $"| " + $"Available Seats: {f.AvailableSeats} | " +
                 $"Ticket Price: {f.TicketPrice} | " + 
                 $"Status: {f.Status}");
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // EASY 05 — Schedule a Flight
        // ─────────────────────────────────────────────────────────────────────
        public static void ScheduleFlight()
        {
            Console.WriteLine("\n=== Schedule New Flight ===");

            // Display operational aircrafts
            Console.WriteLine("\nAvailable Aircrafts:");
            foreach (var aircraft in Context.Aircrafts.Where(a => a.IsOperational))//البحث عن الطائرات التشغيلية:
            {
                Console.WriteLine($"ID: {aircraft.AircraftId} " +
                    $"| Model: {aircraft.Model} " +
                    $"| Seats: {aircraft.TotalSeats}");
            }
            // Read aircraft ID and find the selected aircraft
            Console.Write("\nEnter Aircraft ID: ");
            int aircraftId = int.Parse(Console.ReadLine());

            Aircraft selectedAircraft = Context.Aircrafts.FirstOrDefault(a => a.AircraftId == aircraftId && a.IsOperational);//البحث عن الطائرة المختارة:
            // Check if aircraft exists and is operational
            if (selectedAircraft == null)
            {
                Console.WriteLine("Aircraft not found or not operational.");
                return;
            }
            // Display available pilots
            Console.WriteLine("\nAvailable Pilots:");

            foreach (var pilot in Context.Pilots.Where(p => p.IsAvailable))
            {
                Console.WriteLine($"ID: {pilot.PilotId} | Name: {pilot.PilotName}");
            }

            // Read pilot ID
            Console.Write("\nEnter Pilot ID: ");
            int pilotId = int.Parse(Console.ReadLine());

            // Find selected pilot
            Pilot selectedPilot = Context.Pilots.FirstOrDefault(p => p.PilotId == pilotId && p.IsAvailable);

            // Check if pilot exists
            if (selectedPilot == null)
            {
                Console.WriteLine("Pilot not found or not available.");
                return;
            }
            Console.Write("Enter Origin: ");
            string origin = Console.ReadLine();

            Console.Write("Enter Destination: ");
            string destination = Console.ReadLine();

            Console.Write("Enter Departure Date: ");
            string departureDate = Console.ReadLine();

            Console.Write("Enter Departure Time: ");
            string departureTime = Console.ReadLine();

            Console.Write("Enter Flight Duration (Hours): ");
            int flightDuration = int.Parse(Console.ReadLine());

            Console.Write("Enter Ticket Price: ");
            decimal ticketPrice = decimal.Parse(Console.ReadLine());

            int flightId = Context.Flights.Count + 1;

            string flightCode = $"OA-{flightId}";
            Context.Flights.Add(
       new Flight
       {
           FlightId = flightId,
           FlightCode = flightCode,
           AircraftId = selectedAircraft.AircraftId,
           PilotId = selectedPilot.PilotId,
           Origin = origin,
           Destination = destination,
           DepartureDate = departureDate,
           DepartureTime = departureTime,
           FlightDuration = flightDuration,
           TicketPrice = ticketPrice,
           AvailableSeats = selectedAircraft.TotalSeats,
           Status = "Scheduled"
       });
            // Pilot is now assigned
            selectedPilot.IsAvailable = false;

            Console.WriteLine($"\nFlight scheduled successfully.");
            Console.WriteLine($"Flight Code: {flightCode}");
            Console.WriteLine($"Available Seats: {selectedAircraft.TotalSeats}");
        }

        // ─────────────────────────────────────────────────────────────────────
        // EASY 06 — Book a Flight
        // ─────────────────────────────────────────────────────────────────────
        public static void BookFlight()
        {
            Console.WriteLine("\n=== Book Flight ===");

            // Read Passenger ID
            Console.Write("Enter Passenger ID: ");
            int passengerId = int.Parse(Console.ReadLine());

            Passenger passenger = Context.Passengers.FirstOrDefault(p => p.PassengerId == passengerId);

            if (passenger == null)
            {
                Console.WriteLine("Passenger not found.");
                return;
            }

            // Read destination
            Console.Write("Enter Destination: ");
            string destination = Console.ReadLine();

            // Display available flights
            var availableFlights = Context.Flights.Where(f =>
                f.Destination == destination &&
                f.Status == "Scheduled" &&
                f.AvailableSeats > 0);

            if (!availableFlights.Any())
            {
                Console.WriteLine("No available flights found.");
                return;
            }

            Console.WriteLine("\n=== Available Flights ===");

            foreach (var flight in availableFlights)
            {
                Console.WriteLine($"ID: {flight.FlightId} | Code: {flight.FlightCode} | Seats: {flight.AvailableSeats} | Price: {flight.TicketPrice}");
            }

            // Select flight
            Console.Write("\nEnter Flight ID: ");
            int flightId = int.Parse(Console.ReadLine());

            Flight selectedFlight = Context.Flights.FirstOrDefault(f => f.FlightId == flightId);

            if (selectedFlight == null)
            {
                Console.WriteLine("Flight not found.");
                return;
            }

            // Cannot book if the flight has departed
            if (selectedFlight.Status == "Departed")
            {
                Console.WriteLine("Bookings are not allowed for departed flights.");
                return;
            }

            // Generate Booking ID
            int bookingId = Context.Bookings.Count + 1;

            // Generate Seat Number
            string seatNumber = "S" + bookingId;

            // Create booking
            Context.Bookings.Add(
                new Booking
                {
                    BookingId = bookingId,
                    PassengerId = passengerId,
                    FlightId = flightId,
                    SeatNumber = seatNumber,
                    BookingDate = DateTime.Now.ToShortDateString(),
                    TotalPrice = selectedFlight.TicketPrice,
                    Status = "Confirmed"
                });

            // Decrease available seats
            selectedFlight.AvailableSeats--;

            Console.WriteLine("\nBooking created successfully.");
            Console.WriteLine($"Booking ID: {bookingId}");
            Console.WriteLine($"Seat Number: {seatNumber}");
            Console.WriteLine($"Total Price: {selectedFlight.TicketPrice}");
        }

        // ─────────────────────────────────────────────────────────────────────
        // EASY 07— Cancel a Booking
        // ─────────────────────────────────────────────────────────────────────

        public static void CancelBooking() // edit/update data
        {
            Console.WriteLine("\n=== Cancel Booking ===");

            Console.Write("Enter Booking ID to cancel: ");
            int bookingId = int.Parse(Console.ReadLine());

            Booking booking = Context.Bookings.FirstOrDefault(b => b.BookingId == bookingId);

            Flight flight = Context.Flights.FirstOrDefault(f => f.FlightId == booking.FlightId);

            flight.AvailableSeats++;

            booking.Status = "Cancelled";

            Console.WriteLine($"Booking {bookingId} has been cancelled and the seat is available again.");
        }

        // ─────────────────────────────────────────────────────────────────────
        // EASY 08— Depart a Flight
        // ─────────────────────────────────────────────────────────────────────
        public static void DepartFlight() // edit/update data
        {
            Console.WriteLine("\n=== Depart Flight ===");

            Console.Write("Enter Flight ID: ");
            int flightId = int.Parse(Console.ReadLine());

            Flight flight = Context.Flights.FirstOrDefault(f => f.FlightId == flightId);

            Pilot pilot = Context.Pilots.FirstOrDefault(p => p.PilotId == flight.PilotId);

            flight.Status = "Departed";

            pilot.FlightHours += flight.FlightDuration;

            Console.WriteLine($"Flight {flightId} has departed successfully.");
        }

        // ─────────────────────────────────────────────────────────────────────
        // Hard 09— Cancel a Flight
        // ─────────────────────────────────────────────────────────────────────

       
        public static void CancelFlight() // edit/update data
        {
            Console.WriteLine("\n=== Cancel Flight ===");

            Console.Write("Enter Flight ID to cancel: ");
            int flightId = int.Parse(Console.ReadLine());

            Flight flight = Context.Flights.FirstOrDefault(f => f.FlightId == flightId);

            Pilot pilot = Context.Pilots .FirstOrDefault(p => p.PilotId == flight.PilotId);

            flight.Status = "Cancelled";

            int cancelledBookings = 0;

            foreach (Booking booking in Context.Bookings)
            {
                if (booking.FlightId == flightId && booking.Status == "Confirmed")
                {
                    booking.Status = "Cancelled";
                    cancelledBookings++;
                }
            }

            pilot.IsAvailable = true;

            Console.WriteLine($"Flight {flightId} has been cancelled.");
            Console.WriteLine($"{cancelledBookings} booking(s) were cancelled.");
        }

        // ─────────────────────────────────────────────────────────────────────
        // Hard 10— Passenger Booking History
        // ─────────────────────────────────────────────────────────────────────
     
        public static void PassengerBookingHistory()
        {
            Console.WriteLine("\n=== Passenger Booking History ===");

            Console.Write("Enter Passenger ID: ");
            int passengerId = int.Parse(Console.ReadLine());

            // Get all bookings for the selected passenger
            List<Booking> bookings = Context.Bookings
                .Where(b => b.PassengerId == passengerId)
                .ToList();

            Console.WriteLine($"\n--- Booking History for Passenger (ID: {passengerId}) ---");

            foreach (Booking booking in bookings)
            {
                Flight flight = Context.Flights.FirstOrDefault(f => f.FlightId == booking.FlightId);

                Console.WriteLine($"\nFlight Code   : {flight.FlightCode}");
                Console.WriteLine($"Origin        : {flight.Origin}");
                Console.WriteLine($"Destination   : {flight.Destination}");
                Console.WriteLine($"Departure Date: {flight.DepartureDate}");
                Console.WriteLine($"Seat Number   : {booking.SeatNumber}");
                Console.WriteLine($"Price Paid    : {booking.TotalPrice}");
                Console.WriteLine($"Status        : {booking.Status}");
            }

            decimal totalSpent = bookings
                .Where(b => b.Status == "Confirmed")
                .Sum(b => b.TotalPrice);

            Console.WriteLine($"\nTOTAL AMOUNT SPENT: {totalSpent}");
        }

        // ─────────────────────────────────────────────────────────────────────
        // HARD 11 — Flight Revenue & Load Factor Report
        // ─────────────────────────────────────────────────────────────────────
        public static void FlightRevenueReport()
        {
            Console.WriteLine("\n=== Flight Revenue & Load Factor Report ===");

            var report = Context.Flights
                .Select(f => new
                {
                    f.FlightCode,

                    Route = f.Origin + " -> " + f.Destination,

                    confirmedBookings = Context.Bookings
                        .Count(b => b.FlightId == f.FlightId && b.Status == "Confirmed"),

                    totalRevenue = Context.Bookings
                        .Where(b => b.FlightId == f.FlightId && b.Status == "Confirmed")
                        .Sum(b => b.TotalPrice),

                    loadFactor = (Context.Bookings
                        .Count(b => b.FlightId == f.FlightId && b.Status == "Confirmed")
                        * 100.0) / Context.Aircrafts
                        .First(a => a.AircraftId == f.AircraftId)
                        .TotalSeats
                })
                .OrderByDescending(x => x.totalRevenue)
                .ToList();

            Console.WriteLine("\nFlight Code | Route | Confirmed | Revenue | Load Factor");

            foreach (var flight in report)
            {
                Console.WriteLine($"{flight.FlightCode} | " +
                                  $"{flight.Route} | " +
                                  $"{flight.confirmedBookings} | " +
                                  $"{flight.totalRevenue:C} | " +
                                  $"{flight.loadFactor:F2}%");
            }

            decimal grandTotal = Context.Bookings
                .Where(b => b.Status == "Confirmed")
                .Sum(b => b.TotalPrice);

            Console.WriteLine($"\nGRAND TOTAL REVENUE: {grandTotal:C}");
        }
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("   FLIGHT MANAGEMENT SYSTEM");
                Console.WriteLine("==============================");

                Console.WriteLine("1. Register Passenger");
                Console.WriteLine("2. Add Aircraft");
                Console.WriteLine("3. Register Pilot");
                Console.WriteLine("4. Schedule Flight");
                Console.WriteLine("5. Book Flight");
                Console.WriteLine("6. Cancel Booking");
                Console.WriteLine("7. Depart Flight");
                Console.WriteLine("8. Cancel Flight");
                Console.WriteLine("9. Passenger Booking History");
                Console.WriteLine("10. Flight Report");
                Console.WriteLine("0. Exit");

                Console.Write("\nChoose option: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        RegisterPassenger();
                        break;

                    case 2:
                        AddAircraft();
                        break;

                    case 3:
                        RegisterPilot();
                        break;

                    case 4:
                        ScheduleFlight();
                        break;

                    case 5:
                        BookFlight();
                        break;

                    case 6:
                        CancelBooking();
                        break;

                    case 7:
                        DepartFlight();
                        break;

                    case 8:
                        CancelFlight();
                        break;

                    case 9:
                        PassengerBookingHistory();
                        break;

                    case 10:
                        FlightRevenueReport();
                        break;

                    case 0:
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}