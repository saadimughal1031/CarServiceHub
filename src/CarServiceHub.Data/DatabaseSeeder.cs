using CarServiceHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarServiceHub.Data;

public static class DatabaseSeeder
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Vehicles.AnyAsync() || await context.ServiceCenters.AnyAsync())
        {
            return;
        }

        var center = new ServiceCenter
        {
            Name = "Downtown Auto Care",
            ContactEmail = "contact@downtownautocare.com",
            SubscriptionLevel = SubscriptionLevel.Professional,
            MonthlyFee = 129.99m,
            NextBillingDate = DateTime.UtcNow.AddDays(30),
            IsActive = true
        };

        var vehicle1 = new Vehicle
        {
            Make = "Toyota",
            Model = "Camry",
            Year = 2020,
            LicensePlate = "ABC123",
            OwnerName = "Ayesha Khan"
        };

        var vehicle2 = new Vehicle
        {
            Make = "Honda",
            Model = "Civic",
            Year = 2019,
            LicensePlate = "XYZ789",
            OwnerName = "Osama Latif"
        };

        var service1 = new ServiceRecord
        {
            Vehicle = vehicle1,
            Title = "Oil Change",
            Description = "Full synthetic oil and filter replacement.",
            ServiceDate = DateTime.UtcNow.AddDays(-25),
            DueDate = DateTime.UtcNow.AddDays(5),
            Cost = 79.99m
        };

        var service2 = new ServiceRecord
        {
            Vehicle = vehicle2,
            Title = "Brake Inspection",
            Description = "Inspect pads, rotors, and brake fluid.",
            ServiceDate = DateTime.UtcNow.AddDays(-40),
            DueDate = DateTime.UtcNow.AddDays(2),
            Cost = 49.99m
        };

        var reminder1 = new Reminder
        {
            Vehicle = vehicle1,
            Title = "Engine Service Reminder",
            Message = "Schedule your 10,000 km engine inspection.",
            ReminderDate = DateTime.UtcNow.AddDays(3),
            CustomLeadDays = 3,
            Frequency = ReminderFrequency.OneTime,
            IsSent = false
        };

        var reminder2 = new Reminder
        {
            Vehicle = vehicle2,
            Title = "Tire Rotation Reminder",
            Message = "Rotate tires before the next long trip.",
            ReminderDate = DateTime.UtcNow.AddDays(1),
            CustomLeadDays = 1,
            Frequency = ReminderFrequency.OneTime,
            IsSent = false
        };

        await context.ServiceCenters.AddAsync(center);
        await context.Vehicles.AddRangeAsync(vehicle1, vehicle2);
        await context.ServiceRecords.AddRangeAsync(service1, service2);
        await context.Reminders.AddRangeAsync(reminder1, reminder2);
        await context.SaveChangesAsync();
    }
}
