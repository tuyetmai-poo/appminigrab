namespace appminigrab.Models
{
    public enum TripStatus
    {
        Searching,
        Accepted,
        PickingUp,
        InProgress,
        Completed,
        Paid
    }

    public class Trip
    {
        public int Id { get; set; }

        public string Pickup { get; set; }
        public string Destination { get; set; }

        public double PickupLat { get; set; }
        public double PickupLng { get; set; }

        public double DriverLat { get; set; }
        public double DriverLng { get; set; }

        public int? DriverId { get; set; }
        public TripStatus Status { get; set; }

        public double Price { get; set; }
    }
}
