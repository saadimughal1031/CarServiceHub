using CarServiceHub.Data;
using CarServiceHub.Domain;
using CarServiceHub.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "CarServiceHub.db"));

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddScoped<ICarServiceHubService, CarServiceHubService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DatabaseSeeder.InitializeAsync(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/vehicles", async (ICarServiceHubService service) => Results.Ok(await service.GetVehiclesAsync()));
app.MapGet("/reminders", async (ICarServiceHubService service) => Results.Ok(await service.GetRemindersAsync()));
app.MapGet("/servicecenters", async (ICarServiceHubService service) => Results.Ok(await service.GetServiceCentersAsync()));
app.MapGet("/reports", async (ICarServiceHubService service) => Results.Ok(await service.GetReportSummaryAsync()));
app.MapGet("/upcoming-services", async (ICarServiceHubService service) => Results.Ok(await service.GetUpcomingServiceRecordsAsync()));

app.MapPost("/vehicles", async (Vehicle vehicle, ICarServiceHubService service) =>
{
    await service.AddVehicleAsync(vehicle);
    return Results.Created($"/vehicles/{vehicle.Id}", vehicle);
});

app.MapPost("/reminders", async (Reminder reminder, ICarServiceHubService service) =>
{
    await service.AddReminderAsync(reminder);
    return Results.Created($"/reminders/{reminder.Id}", reminder);
});

app.MapPost("/servicecenters", async (ServiceCenter serviceCenter, ICarServiceHubService service) =>
{
    await service.AddServiceCenterAsync(serviceCenter);
    return Results.Created($"/servicecenters/{serviceCenter.Id}", serviceCenter);
});

app.Run();
