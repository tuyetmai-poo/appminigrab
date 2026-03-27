using Microsoft.AspNetCore.Mvc;
using appminigrab.Models;
using appminigrab.Data;
using System.Linq;

namespace appminigrab.Controllers
{
    public class RideController : Controller
    {
        public IActionResult Index()
        {  return View(); 
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Trip trip)
        {
            trip.Id = Data.Trips.Count + 1;
            trip.Status = TripStatus.Searching;

            var driver = Data.Drivers
                .Where(d => d.IsAvailable)
                .OrderBy(d => Distance(d.Lat, d.Lng, trip.PickupLat, trip.PickupLng))
                .FirstOrDefault();

            if (driver != null)
            {
                trip.DriverId = driver.Id;
                trip.DriverLat = driver.Lat;
                trip.DriverLng = driver.Lng;
                trip.Status = TripStatus.Accepted;

                driver.IsAvailable = false;
            }

            trip.Price = Distance(trip.PickupLat, trip.PickupLng, 21.60, 105.85) * 10000;

            Data.Trips.Add(trip);

            return RedirectToAction("Index");
        }

        public IActionResult UpdateStatus(int id)
        {
            var trip = Data.Trips.FirstOrDefault(t => t.Id == id);

            if (trip == null) return NotFound();

            switch (trip.Status)
            {
                case TripStatus.Accepted:
                    trip.Status = TripStatus.PickingUp;
                    break;
                case TripStatus.PickingUp:
                    trip.Status = TripStatus.InProgress;
                    break;
                case TripStatus.InProgress:
                    trip.Status = TripStatus.Completed;

                    var driver = Data.Drivers.FirstOrDefault(d => d.Id == trip.DriverId);
                    if (driver != null)
                        driver.IsAvailable = true;
                    break;
            }

            trip.DriverLat += 0.001;
            trip.DriverLng += 0.001;

            return RedirectToAction("Index");
        }

        public IActionResult Map(int id)
        {
            var trip = Data.Trips.FirstOrDefault(t => t.Id == id);
            return View(trip);
        }

        private double Distance(double lat1, double lng1, double lat2, double lng2)
        {
            return Math.Sqrt(Math.Pow(lat1 - lat2, 2) + Math.Pow(lng1 - lng2, 2));
        }
    }
}