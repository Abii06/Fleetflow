
using ConsoleApp.DAO.Implementation;
using FleetFlow.DAO.Interfaces;
using FleetFlow.DAO.Implementation;
using FleetFlow.Services.Interfaces;
using FleetFlow.Services.Implementation;
using FleetFlow.Reports;

namespace FleetFlow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("==================================");
                Console.WriteLine("       FLEETFLOW SYSTEM");
                Console.WriteLine("==================================");

                Console.WriteLine("\nDatabase connection successful.");

                // 2. Create repositories
                IVehicleRepository vehicleRepository =
                    new VehicleRepository();

                IBranchRepository branchRepository =
                    new BranchRepository();

                ICustomerRepository customerRepository =
                    new CustomerRepository();

                IRentalRepository rentalRepository =
                    new RentalRepository(
                        vehicleRepository,
                        customerRepository);

                IMaintenanceLogRepository maintenanceLogRepository =
                    new MaintenanceLogRepository(vehicleRepository);

                IInvoiceRepository invoiceRepository =
                    new InvoiceRepository(rentalRepository);

                // 3. Create services
                IVehicleService vehicleService =
                    new VehicleService(vehicleRepository);

                IBranchService branchService =
                    new BranchService(
                        branchRepository,
                        vehicleRepository);

                ICustomerService customerService =
                    new CustomerService(customerRepository);

                IRentalService rentalService =
                    new RentalService(
                        rentalRepository,
                        vehicleRepository,
                        customerRepository);

                IMaintenanceLogService maintenanceLogService =
                    new MaintenanceLogService(
                        maintenanceLogRepository,
                        vehicleRepository);

                IInvoiceService invoiceService =
                    new InvoiceService(
                        invoiceRepository,
                        rentalRepository);

                // 4. Create report generator
                ReportGenerator reportGenerator =
                    new ReportGenerator();

                // 5. Create individual modules
                VehicleModule vehicleModule =
                    new VehicleModule(vehicleService, branchService);

                BranchModule branchModule =
                    new BranchModule(branchService);

                CustomerModule customerModule =
                    new CustomerModule(customerService);

                RentalModule rentalModule =
                    new RentalModule(
                        rentalService,
                        vehicleService,
                        customerService);

                MaintenanceModule maintenanceModule =
                    new MaintenanceModule(
                        maintenanceLogService,
                        vehicleService);

                InvoiceModule invoiceModule =
                    new InvoiceModule(
                        invoiceService,
                        rentalService);

                DomainOperationsModule domainOperationsModule =
                    new DomainOperationsModule(
                        vehicleService,
                        branchService,
                        customerService,
                        rentalService,
                        maintenanceLogService);

                ReportModule reportModule =
                    new ReportModule(
                        vehicleService,
                        rentalService,
                        invoiceService,
                        reportGenerator);

                ConcurrencyModule concurrencyModule =
                    new ConcurrencyModule(
                        branchService,
                        rentalService,
                        invoiceService);

                // 6. Create main module
                MainModule mainModule = new MainModule(
                    vehicleModule,
                    branchModule,
                    customerModule,
                    rentalModule,
                    maintenanceModule,
                    invoiceModule,
                    domainOperationsModule,
                    reportModule,
                    concurrencyModule);

                // 7. Start application
                mainModule.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nApplication error:");
                Console.WriteLine(ex.ToString());
            }

        }
    }
}
