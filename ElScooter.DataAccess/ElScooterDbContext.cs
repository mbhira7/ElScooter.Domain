using Microsoft.EntityFrameworkCore;
using ElScooter.Domain;

namespace ElScooter.DataAccess
{
	public class ElScooterDbContext : DbContext
	{
		public DbSet<Scooter> Scooter => Set<Scooter>();
		public DbSet<User> User => Set<User>();
		public DbSet<Trip> Trip => Set<Trip>();

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseNpgsql(
			"Host = localhost:5433; " +
			"Username = postgres; " +
			"Password = secret; " +
			"Database = elscooter;")
				.UseLowerCaseNamingConvention();
		}

	}
}
