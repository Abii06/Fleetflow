
namespace FleetFlow.Entities
{
    public abstract class Vehicle : IRateCalculable
    {
        private int _vehicleID;
        private string _plateNumber;
        private int _mileage;
        private string _status;
        private string? _make;
        private string? _model;

        protected Vehicle()
        {
            _vehicleID = 0;
            _plateNumber = string.Empty;
            _mileage = 0;
            _status = "Available";
        }

        protected Vehicle(int vehicleID, string plateNumber, int mileage, string status)
        {
            VehicleID = vehicleID;
            PlateNumber = plateNumber;
            Mileage = mileage;
            Status = status;
        }

        public int? BranchID { get; internal set; }
        public int VehicleID
        {
            get { return _vehicleID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Vehicle ID cannot be negative.");

                _vehicleID = value;
            }
        }
        public void AssignToBranch(int branchId)
        {
            if (branchId <= 0)
                throw new ArgumentException("Invalid branch ID.");

            BranchID = branchId;
        }
        public string? Make
        {
            get { return _make; }
            set { _make = value; }
        }

        public string? Model
        {
            get { return _model; }
            set { _model = value; }
        }
        public string Category
        {
            get
            {
                return this is Car ? "Car" : "Van";
            }
        }

        public string PlateNumber
        {
            get { return _plateNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Plate number cannot be empty.");

                _plateNumber = value;
            }
        }

        public int Mileage
        {
            get { return _mileage; }
            set
            {
                if (value < _mileage)
                    throw new ArgumentException("Mileage cannot decrease.");

                _mileage = value;
            }
        }

        public string Status
        {
            get { return _status; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Status cannot be empty.");

                _status = value;
            }
        }

        public int LastServiceMileage { get; private set; }

        public void RecordMaintenance()
        {
            LastServiceMileage = Mileage;
        }

        public void MarkUnavailable()
        {
            Status = "Unavailable";
        }

        public abstract decimal CalculateDailyRate();
    }
}
