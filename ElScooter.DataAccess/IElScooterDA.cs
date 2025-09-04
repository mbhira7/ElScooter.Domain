using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElScooter.Domain;

namespace ElScooter.DataAccess
{
	public interface IElScooterDA
	{
		public int CreateScooter(Scooter scooter);
		public int CreateUser(User user);
		public int CreateTrip(Trip trip);
		public List<Scooter>? GetAvailableScootersBatteryAbove20();
		public ICollection<Trip>? GetTripsForUserById(int userId);
		//private ICollection<Trip> GetTripsForUser(User user);
		public double CalculateAvgCostPrKm();
		public User? FindUserWithMostTrips();
	}
}
