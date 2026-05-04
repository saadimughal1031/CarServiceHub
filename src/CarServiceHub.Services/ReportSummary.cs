namespace CarServiceHub.Services;

public class ReportSummary
{
    public int VehicleCount { get; set; }
    public int UpcomingServiceCount { get; set; }
    public int ActiveServiceCenterCount { get; set; }
    public decimal TotalSubscriptionRevenue { get; set; }
    public int PendingReminderCount { get; set; }
}
