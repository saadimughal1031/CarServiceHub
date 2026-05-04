using CarServiceHub.Data;
using CarServiceHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarServiceHub.Services;

public class CarServiceHubService : ICarServiceHubService
{
    private readonly AppDbContext _context;

    public CarServiceHubService(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddReminderAsync(Reminder reminder)
    {
        reminder.CreatedAt = DateTime.UtcNow;
        await _context.Reminders.AddAsync(reminder);
        await _context.SaveChangesAsync();
    }

    public async Task AddServiceCenterAsync(ServiceCenter serviceCenter)
    {
        serviceCenter.CreatedAt = DateTime.UtcNow;
        await _context.ServiceCenters.AddAsync(serviceCenter);
        await _context.SaveChangesAsync();
    }

    public async Task AddVehicleAsync(Vehicle vehicle)
    {
        await _context.Vehicles.AddAsync(vehicle);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Vehicle>> GetVehiclesAsync()
    {
        return await _context.Vehicles
            .Include(v => v.Reminders)
            .Include(v => v.ServiceRecords)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Reminder>> GetRemindersAsync(bool onlyPending = true)
    {
        var query = _context.Reminders
            .Include(r => r.Vehicle)
            .AsNoTracking();

        if (onlyPending)
        {
            query = query.Where(r => !r.IsSent);
        }

        return await query.OrderBy(r => r.ReminderDate).ToListAsync();
    }

    public async Task<IEnumerable<ServiceCenter>> GetServiceCentersAsync()
    {
        return await _context.ServiceCenters.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<IEnumerable<ServiceRecord>> GetServiceRecordsForVehicleAsync(int vehicleId)
    {
        return await _context.ServiceRecords
            .Where(r => r.VehicleId == vehicleId)
            .OrderByDescending(r => r.DueDate)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<ServiceRecord>> GetUpcomingServiceRecordsAsync()
    {
        return await _context.ServiceRecords
            .Include(r => r.Vehicle)
            .Where(r => r.DueDate >= DateTime.UtcNow.AddDays(-30))
            .OrderBy(r => r.DueDate)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ReportSummary> GetReportSummaryAsync()
    {
        var vehicles = await _context.Vehicles.CountAsync();
        var upcomingServices = await _context.ServiceRecords.CountAsync(r => r.DueDate <= DateTime.UtcNow.AddDays(14));
        var activeCenters = await _context.ServiceCenters.CountAsync(c => c.IsActive);
        var totalRevenue = await _context.ServiceCenters.SumAsync(c => c.MonthlyFee);
        var dueReminders = await _context.Reminders.CountAsync(r => r.ReminderDate <= DateTime.UtcNow && !r.IsSent);

        return new ReportSummary
        {
            VehicleCount = vehicles,
            UpcomingServiceCount = upcomingServices,
            ActiveServiceCenterCount = activeCenters,
            TotalSubscriptionRevenue = totalRevenue,
            PendingReminderCount = dueReminders
        };
    }

    public async Task MarkReminderSentAsync(int reminderId)
    {
        var reminder = await _context.Reminders.FindAsync(reminderId);
        if (reminder is null)
        {
            return;
        }

        reminder.IsSent = true;
        await _context.SaveChangesAsync();
    }
}
