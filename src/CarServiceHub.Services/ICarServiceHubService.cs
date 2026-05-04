using CarServiceHub.Domain;

namespace CarServiceHub.Services;

public interface ICarServiceHubService
{
    Task<IEnumerable<Vehicle>> GetVehiclesAsync();
    Task<IEnumerable<Reminder>> GetRemindersAsync(bool onlyPending = true);
    Task<IEnumerable<ServiceCenter>> GetServiceCentersAsync();
    Task<IEnumerable<ServiceRecord>> GetUpcomingServiceRecordsAsync();
    Task<ReportSummary> GetReportSummaryAsync();
    Task AddVehicleAsync(Vehicle vehicle);
    Task AddReminderAsync(Reminder reminder);
    Task AddServiceCenterAsync(ServiceCenter serviceCenter);
    Task MarkReminderSentAsync(int reminderId);
    Task<IEnumerable<ServiceRecord>> GetServiceRecordsForVehicleAsync(int vehicleId);
}
