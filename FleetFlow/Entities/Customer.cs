
namespace FleetFlow.Entities
{
    public class Customer
    {
        private int _customerID;
        private string _firstName;
        private string _lastName;
        private string _licenseNumber;
        private string? _phone;

        public Customer()
        {
            _customerID = 0;
            _firstName = string.Empty;
            _lastName = string.Empty;
            _licenseNumber = string.Empty;
            _phone = null;
        }

        public Customer(int customerID, string firstName,
                        string lastName, string licenseNumber)
        {
            CustomerID = customerID;
            FirstName = firstName;
            LastName = lastName;
            LicenseNumber = licenseNumber;
        }

        public int CustomerID
        {
            get { return _customerID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customer ID cannot be negative.");

                _customerID = value;
            }
        }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("First name cannot be empty.");

                _firstName = value;
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Last name cannot be empty.");

                _lastName = value;
            }
        }

        public string LicenseNumber
        {
            get { return _licenseNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("License number cannot be empty.");

                _licenseNumber = value;
            }
        }
        public string? Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        public void ValidateLicense()
        {
            if (string.IsNullOrWhiteSpace(LicenseNumber))
                throw new ArgumentException("License number is required.");
        }

        public void ValidateLicense(IEnumerable<Customer> existingCustomers)
        {
            ValidateLicense();

            foreach (Customer customer in existingCustomers)
            {
                if (!ReferenceEquals(customer, this) &&
                    customer.LicenseNumber.Equals(
                        LicenseNumber,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("License number must be unique.");
                }
            }
        }
    }
}
