
using System;

namespace FleetFlow.Exceptions
{
    public class InvalidLicenseException : Exception
    {
        public InvalidLicenseException()
            : base("The customer driving license is invalid.")
        {
        }

        public InvalidLicenseException(string message)
            : base(message)
        {
        }
        public InvalidLicenseException(string message, Exception innerException)
    : base(message, innerException)
        {
        }
    }
}
