
using System.Collections.Generic;
using FleetFlow.Entities;

namespace FleetFlow.DAO.Interfaces
{
    public interface IMaintenanceLogRepository
    {
        void AddMaintenanceLog(MaintenanceLog log);
        MaintenanceLog? GetMaintenanceLogById(int logId);
        List<MaintenanceLog> GetAllMaintenanceLogs();
        void UpdateMaintenanceLog(MaintenanceLog log);
        void DeleteMaintenanceLog(int logId);
    }
}
