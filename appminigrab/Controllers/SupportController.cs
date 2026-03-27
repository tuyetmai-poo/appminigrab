using appminigrab.Models;
using Microsoft.AspNetCore.Mvc;
using appminigrab.Data;
using System.Linq;
using System;
namespace appminigrab.Controllers
{
    public class SupportController : Controller
    {
        public IActionResult Create(int tripId)
        {
            ViewBag.TripId = tripId;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Complaint c)
        {
            c.Id = Data.Complaints.Count + 1;
            Data.Complaints.Add(c);

            return RedirectToAction("Index", "Ride");
        }
    }
}
