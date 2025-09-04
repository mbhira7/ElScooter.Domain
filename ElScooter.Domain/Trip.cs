using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElScooter.Domain
{
	public class Trip
	{
		public int Id { get; set; }
		public DateTime StartTime {  get; set; }
		public DateTime EndTime { get; set; }
		public int Distance { get; set; }
		public int Cost { get; set; }

		//FK
		public int ScooterId { get; set; }
		public int UserId { get; set; }
		
		//Navigation properties
		public Scooter? Scooter { get; set; }
		public User? User { get; set; }
	}
}
