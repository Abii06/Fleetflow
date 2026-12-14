
using System;

namespace FleetFlow.Exceptions
{
    public class BranchTransferException : Exception
    {
        public BranchTransferException()
            : base("The vehicle could not be transferred to the destination branch.")
        {
        }

        public BranchTransferException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public BranchTransferException(string message)
            : base(message)
        {
        }
    }
}
