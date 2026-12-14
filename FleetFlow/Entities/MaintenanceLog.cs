
using System;

namespace FleetFlow.Entities
{
    public class MaintenanceLog
    {
        private int _logID;
        private Vehicle _vehicle;
        private DateOnly _serviceDate;
        private string _description;
        private decimal _cost;
        private bool _isScheduled;

        public MaintenanceLog()
        {
            _logID = 0;
            _vehicle = null!;
            _serviceDate = DateOnly.FromDateTime(DateTime.Today);
            _description = string.Empty;
            _cost = 0;
            _isScheduled = false;
        }

        public MaintenanceLog(int logID, Vehicle vehicle,
                              DateOnly serviceDate,
                              string description, decimal cost)
        {
            LogID = logID;
            Vehicle = vehicle;
            ServiceDate = serviceDate;
            Description = description;
            Cost = cost;
            _isScheduled = false;
        }

        // Properties
        public int LogID
        {
            get { return _logID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Log ID cannot be negative.");

                _logID = value;
            }
        }

        public Vehicle Vehicle
        {
            get { return _vehicle; }
            set
            {
                _vehicle = value ??
                    throw new ArgumentNullException(nameof(value));
            }
        }

        public DateOnly ServiceDate
        {
            get { return _serviceDate; }
            set { _serviceDate = value; }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");

                _description = value;
            }
        }

        public decimal Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Maintenance cost cannot be negative.");

                _cost = value;
            }
        }

        public bool IsScheduled
        {
            get { return _isScheduled; }
        }

        public void Schedule()
        {
            if (_isScheduled)
                throw new InvalidOperationException("Maintenance is already scheduled.");

            _isScheduled = true;
        }
    }
}
