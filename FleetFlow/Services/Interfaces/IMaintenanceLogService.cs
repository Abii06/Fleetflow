
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.Services.Interfaces
{
    public interface IMaintenanceLogService
    {
        MaintenanceLog GetMaintenanceLogById(int maintenanceLogId);

        List<MaintenanceLog> GetAllMaintenanceLogs();

        void AddMaintenanceLog(MaintenanceLog maintenanceLogData);

        void UpdateMaintenanceLog(MaintenanceLog maintenanceLogData);

        void DeleteMaintenanceLog(int maintenanceLogId);

        void ScheduleMaintenance(int maintenanceLogId);

    }
}
