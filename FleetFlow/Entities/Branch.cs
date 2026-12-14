
using System;
using System.Collections.Generic;
using System.Linq;

namespace FleetFlow.Entities
{
    public class Branch
    {
        private int _branchID;
        private string _branchName;
        private string? _city;
        private readonly List<Vehicle> _fleet;

        public Branch()
        {
            _branchID = 0;
            _branchName = string.Empty;
            _city = null;
            _fleet = new List<Vehicle>();
        }

        public Branch(int branchID, string branchName)
        {
            BranchID = branchID;
            BranchName = branchName;
            _city = null;
            _fleet = new List<Vehicle>();
        }

        public int BranchID
        {
            get { return _branchID; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Branch ID cannot be negative.");

                _branchID = value;
            }
        }

        public string BranchName
        {
            get { return _branchName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Branch name cannot be empty.");

                _branchName = value;
            }
        }

        public string? City
        {
            get { return _city; }
            set { _city = value; }
        }

        public IReadOnlyList<Vehicle> Fleet
        {
            get { return _fleet.AsReadOnly(); }
        }

        public void AddVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            if (_fleet.Any(v => v.VehicleID == vehicle.VehicleID))
                throw new InvalidOperationException(
                    "Vehicle already exists in this branch.");

            if (vehicle.BranchID.HasValue)
                throw new InvalidOperationException(
                    "Vehicle already belongs to a branch. Transfer it instead.");

            _fleet.Add(vehicle);
            vehicle.AssignToBranch(BranchID);
        }

        public List<Vehicle> GetAvailableVehicles()
        {
            return _fleet
                .Where(vehicle => vehicle.Status == "Available")
                .ToList();
        }

        public void TransferVehicle(Vehicle vehicle, Branch toBranch)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            if (toBranch == null)
                throw new ArgumentNullException(nameof(toBranch));

            if (BranchID == toBranch.BranchID)
                throw new InvalidOperationException(
                    "Source and destination branches cannot be the same.");

            if (!_fleet.Contains(vehicle))
                throw new InvalidOperationException(
                    "Vehicle does not belong to this branch.");

            if (toBranch._fleet.Any(v => v.VehicleID == vehicle.VehicleID))
                throw new InvalidOperationException(
                    "Vehicle already exists in destination branch.");

            if (vehicle.Status != "Available")
                throw new InvalidOperationException(
                    "Cannot transfer a vehicle while it has an open rental.");

            _fleet.Remove(vehicle);

            vehicle.AssignToBranch(toBranch.BranchID);

            toBranch._fleet.Add(vehicle);
        }
    }
}
