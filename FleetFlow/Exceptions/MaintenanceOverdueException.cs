
using System;

namespace FleetFlow.Exceptions
{
    public class MaintenanceOverdueException : Exception
    {
        public MaintenanceOverdueException()
            : base("The vehicle is overdue for maintenance.")
        {
        }

        public MaintenanceOverdueException(string message)
            : base(message)
        {
        }
    }
}
