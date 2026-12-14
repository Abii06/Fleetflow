
namespace FleetFlow.Entities
{
    public class Car : Vehicle
    {
        private int _seatingCapacity;

        public Car() : base()
        {
            _seatingCapacity = 5;
        }

        public Car(int vehicleID, string plateNumber, int mileage,
                   string status, int seatingCapacity)
            : base(vehicleID, plateNumber, mileage, status)
        {
            SeatingCapacity = seatingCapacity;
        }

        public int SeatingCapacity
        {
            get { return _seatingCapacity; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Seating capacity must be greater than zero.");

                _seatingCapacity = value;
            }
        }

        public override decimal CalculateDailyRate()
        {
            return SeatingCapacity * 100;
        }
    }
}
