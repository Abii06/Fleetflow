
namespace FleetFlow.Entities
{
    public class Van : Vehicle
    {
        private decimal _cargoVolumeM3;

        public Van() : base()
        {
            _cargoVolumeM3 = 5.0m;
        }

        public Van(int vehicleID, string plateNumber, int mileage,
                   string status, decimal cargoVolumeM3)
            : base(vehicleID, plateNumber, mileage, status)
        {
            CargoVolumeM3 = cargoVolumeM3;
        }

        public decimal CargoVolumeM3
        {
            get { return _cargoVolumeM3; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Cargo volume must be greater than zero.");

                _cargoVolumeM3 = value;
            }
        }

        public override decimal CalculateDailyRate()
        {
            return CargoVolumeM3 * 200;
        }
    }
}
