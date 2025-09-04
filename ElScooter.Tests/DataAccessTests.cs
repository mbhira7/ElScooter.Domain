using ElScooter.DataAccess;
using ElScooter.Domain;
using NUnit.Framework.Legacy;
namespace ElScooter.Tests
{
	public class DataAccessTests
	{
		
		private Scooter _s1;
		private Scooter _s2;

		/*[SetUp]
		public void Setup()
		{
			using ElScooterDbContext db = new();
			ElScooterDA elScooterDA = new(db);

			//Creates scooters
			_s1 = new Scooter { Brand = "Xiaomi", BatteryCapacity = 90, Status = ScooterStatus.Available};
			_s2 = new Scooter { Brand = "Segway", BatteryCapacity = 30, Status = ScooterStatus.Charging};

			elScooterDA.CreateScooter(_s1);
			elScooterDA.CreateScooter(_s2);

			//Creates users
			var u1 = new User { Name = "Ada Lovelace", PhoneNr = "+4711111111" };
			var u2 = new User { Name = "Linus Torvalds", PhoneNr = "+4722222222" };

			elScooterDA.CreateUser(u1);
			elScooterDA.CreateUser(u2);

			//Creates trips
			var t1 = new Trip
			{
				
				Distance = 50,
				Cost = 200,
				User = u1,
				Scooter = _s1
			};

			var t2 = new Trip
			{
				
				Distance = 20,
				Cost = 120,
				User = u1,
				Scooter = _s2
			};

			var t3 = new Trip
			{
				
				Distance = 70,
				Cost = 420,
				User = u2,
				Scooter = _s1
			};

			elScooterDA.CreateTrip(t1);
			elScooterDA.CreateTrip(t2);
			elScooterDA.CreateTrip(t3);
		}*/

		[Test]
		public void GetAvailableScootersBatteryAbove20()
		{

			_s1 = new Scooter { Brand = "Xiaomi", BatteryCapacity = 90, Status = ScooterStatus.Available };
			_s2 = new Scooter { Brand = "Segway", BatteryCapacity = 30, Status = ScooterStatus.Charging };

			using ElScooterDbContext db = new();
			ElScooterDA elScooterDA = new(db);

			elScooterDA.CreateScooter(_s1);
			elScooterDA.CreateScooter(_s2);

			List<Scooter>? result = elScooterDA.GetAvailableScootersBatteryAbove20();

			CollectionAssert.AreEqual(
	new List<string> { _s1.Brand },
	result.Select(s => s.Brand).ToList()
);
		}
	}
}
