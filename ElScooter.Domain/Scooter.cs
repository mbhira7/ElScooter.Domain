namespace ElScooter.Domain
{
    public class Scooter
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public int BatteryCapacity { get; set; }
		public ScooterStatus Status { get; set; }

		//Navigation properties
		public ICollection<Trip>? Trips { get; set; }
    }
}
