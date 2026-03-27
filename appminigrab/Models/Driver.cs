namespace appminigrab.Models
{
    public class Driver
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsAvailable { get; set; }

        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}
