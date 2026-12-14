
using System;

namespace FleetFlow.Exceptions
{
    public class InvalidRentalPeriodException : Exception
    {
        public InvalidRentalPeriodException()
            : base("The rental period is invalid.")
        {
        }

        public InvalidRentalPeriodException(string message)
            : base(message)
        {
        }
    }
}
