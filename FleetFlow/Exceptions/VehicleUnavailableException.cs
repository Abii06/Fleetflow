
using System;

namespace FleetFlow.Exceptions
{
    public class VehicleUnavailableException : Exception
    {
        public VehicleUnavailableException()
            : base("The vehicle is currently unavailable.")
        {
        }

        public VehicleUnavailableException(string message)
            : base(message)
        {
        }
    }
}
