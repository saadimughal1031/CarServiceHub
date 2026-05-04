using System;
using System.Collections.Generic;

namespace CarServiceHub.Domain;

public enum ReminderFrequency
{
    OneTime,
    Weekly,
    Monthly
}

public enum SubscriptionLevel
{
    Basic,
    Professional,
    Enterprise
}

public class Vehicle
{
    public int Id { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;

    public IList<ServiceRecord> ServiceRecords { get; set; } = new List<ServiceRecord>();
    public IList<Reminder> Reminders { get; set; } = new List<Reminder>();
}

public class ServiceRecord
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ServiceDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Cost { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Reminder
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime ReminderDate { get; set; }
    public bool IsSent { get; set; }
    public int CustomLeadDays { get; set; }
    public ReminderFrequency Frequency { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ServiceCenter
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public SubscriptionLevel SubscriptionLevel { get; set; }
    public decimal MonthlyFee { get; set; }
    public DateTime NextBillingDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
