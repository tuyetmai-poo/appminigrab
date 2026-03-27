using appminigrab.Models;
using System.Collections.Generic;

namespace appminigrab.Data
{
    public static class Data
    {
        public static List<Driver> Drivers = new List<Driver>
        {
            new Driver { Id = 1, Name = "A", IsAvailable = true, Lat = 21.59, Lng = 105.84 },
            new Driver { Id = 2, Name = "B", IsAvailable = true, Lat = 21.60, Lng = 105.85 }
        };

        public static List<Trip> Trips = new List<Trip>();

        public static List<Payment> Payments = new List<Payment>();
        public static List<Complaint> Complaints = new List<Complaint>();
    }
}
