using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElScooter.Domain
{
	public class User
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string PhoneNr { get; set; } = string.Empty;

		//Navigation properties
		public ICollection<Trip>? Trips { get; set; }
	}
}
