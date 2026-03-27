namespace appminigrab.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public double Amount { get; set; }
        public bool IsPaid { get; set; }
    }
}
