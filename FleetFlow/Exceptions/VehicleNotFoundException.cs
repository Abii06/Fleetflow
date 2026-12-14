
using System;

namespace FleetFlow.Exceptions
{
	public class VehicleNotFoundException : Exception
	{
		public VehicleNotFoundException()
			: base("The requested vehicle was not found.")
		{
		}

		public VehicleNotFoundException(string message)
			: base(message)
		{
		}
	}
}
