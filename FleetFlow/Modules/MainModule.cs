
using System;

namespace FleetFlow
{
    public class MainModule
    {
        private readonly VehicleModule _vehicleModule;
        private readonly BranchModule _branchModule;
        private readonly CustomerModule _customerModule;
        private readonly RentalModule _rentalModule;
        private readonly MaintenanceModule _maintenanceModule;
        private readonly InvoiceModule _invoiceModule;
        private readonly DomainOperationsModule _domainOperationsModule;
        private readonly ReportModule _reportModule;
        private readonly ConcurrencyModule _concurrencyModule;

        public MainModule(
            VehicleModule vehicleModule,
            BranchModule branchModule,
            CustomerModule customerModule,
            RentalModule rentalModule,
            MaintenanceModule maintenanceModule,
            InvoiceModule invoiceModule,
            DomainOperationsModule domainOperationsModule,
            ReportModule reportModule,
            ConcurrencyModule concurrencyModule)
        {
            _vehicleModule = vehicleModule;
            _branchModule = branchModule;
            _customerModule = customerModule;
            _rentalModule = rentalModule;
            _maintenanceModule = maintenanceModule;
            _invoiceModule = invoiceModule;
            _domainOperationsModule = domainOperationsModule;
            _reportModule = reportModule;
            _concurrencyModule = concurrencyModule;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("          FLEETFLOW MENU");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Vehicle Management");
                Console.WriteLine("2. Branch Management");
                Console.WriteLine("3. Customer Management");
                Console.WriteLine("4. Rental Management");
                Console.WriteLine("5. Maintenance Management");
                Console.WriteLine("6. Invoice Management");
                Console.WriteLine("7. Domain Operations");
                Console.WriteLine("8. Reports");
                Console.WriteLine("9. Concurrency Demonstrations");
                Console.WriteLine("0. Exit");
                Console.WriteLine("==================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _vehicleModule.Run();
                        break;

                    case "2":
                        _branchModule.Run();
                        break;

                    case "3":
                        _customerModule.Run();
                        break;

                    case "4":
                        _rentalModule.Run();
                        break;

                    case "5":
                        _maintenanceModule.Run();
                        break;

                    case "6":
                        _invoiceModule.Run();
                        break;

                    case "7":
                        _domainOperationsModule.Run();
                        break;

                    case "8":
                        _reportModule.Run();
                        break;

                    case "9":
                        _concurrencyModule.Run();
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("\nExiting FleetFlow...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}
