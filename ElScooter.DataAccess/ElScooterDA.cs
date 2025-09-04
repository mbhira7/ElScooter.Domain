using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElScooter.Domain;
using Microsoft.EntityFrameworkCore;

namespace ElScooter.DataAccess
{
	public class ElScooterDA : IElScooterDA
	{
		private readonly ElScooterDbContext _db;

		public ElScooterDA(ElScooterDbContext context)
		{
			_db = context;
		}

		public int CreateScooter(Scooter scooter)
		{
			_db.Scooter.Add(scooter);
			_db.SaveChanges();
			return scooter.Id;
		}

		public int CreateUser(User user)
		{
			_db.User.Add(user);
			_db.SaveChanges();
			return user.Id;
		}

		public int CreateTrip(Trip trip)
		{
			_db.Trip.Add(trip);
			_db.SaveChanges();
			return trip.Id;
		}

		public List<Scooter>? GetAvailableScootersBatteryAbove20()
		{
			return _db.Scooter.Where(s => s.Status == ScooterStatus.Available && s.BatteryCapacity > 20).ToList();
		}

		public ICollection<Trip>? GetTripsForUserById(int userId)
		{
			User? user = _db.User.Find(userId);
			if (user != null)
			{
				return _db.Trip.Where(t => t.User == user).ToList();
			}
			return null;
		}

		public double CalculateAvgCostPrKm()
		{
			var totalCost = _db.Trip.Sum(t => t.Cost);
			var totalDistance = _db.Trip.Sum(t => t.Distance);

			return totalCost / totalDistance;
		}

		public User? FindUserWithMostTrips()
		{
			return _db.User
			  .Include(u => u.Trips)
			  .OrderByDescending(u => u.Trips!.Count)
			  .FirstOrDefault();
		}

		public void RebuildDatabase()
		{
			

			// Deletes the entire database:
			_db.Database.EnsureDeleted();
			_db.Database.Migrate();
			
		}

		public void ClearDatabase()
		{
			

			_db.Scooter.ExecuteDelete();
			_db.User.ExecuteDelete();
			_db.Trip.ExecuteDelete();

			_db.SaveChanges();
		}
	}
}
