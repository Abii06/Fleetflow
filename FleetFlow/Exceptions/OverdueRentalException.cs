
using System;

namespace FleetFlow.Exceptions
{
    public class OverdueRentalException : Exception
    {
        public OverdueRentalException()
            : base("The rental is overdue.")
        {
        }

        public OverdueRentalException(string message)
            : base(message)
        {
        }
    }
}
