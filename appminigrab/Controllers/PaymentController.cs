using appminigrab.Models;
using appminigrab.Data; 
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System;
namespace appminigrab.Controllers
{
    public class PaymentController : Controller
    {
        public IActionResult Pay(int tripId)
        {
            var trip = Data.Trips.FirstOrDefault(t => t.Id == tripId);

            var payment = new Payment
            {
                Id = Data.Payments.Count + 1,
                TripId = tripId,
                Amount = trip.Price,
                IsPaid = true
            };

            Data.Payments.Add(payment);

            trip.Status = TripStatus.Paid;

            return RedirectToAction("Index", "Ride");
        }
    }
}
