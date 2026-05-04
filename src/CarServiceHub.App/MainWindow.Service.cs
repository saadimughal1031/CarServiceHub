using CarServiceHub.Domain;
using CarServiceHub.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CarServiceHub.App;

public partial class MainWindow
{
    private ICarServiceHubService _service = null!;

    public ObservableCollection<Vehicle> Vehicles { get; } = new();
    public ObservableCollection<Reminder> Reminders { get; } = new();
    public ObservableCollection<ServiceCenter> ServiceCenters { get; } = new();
    public ObservableCollection<ServiceRecord> UpcomingServices { get; } = new();

    private void InitializeServiceHub()
    {
        _service = App.ServiceProvider.GetRequiredService<ICarServiceHubService>();
        DataContext = this;
        ReminderFrequencyComboBox.ItemsSource = Enum.GetValues(typeof(ReminderFrequency));
        CenterLevelComboBox.ItemsSource = Enum.GetValues(typeof(SubscriptionLevel));
        ReminderDatePicker.SelectedDate = DateTime.Today;
        CenterNextBillingDatePicker.SelectedDate = DateTime.Today;
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
        await ShowDueRemindersAsync();
    }

    private async Task LoadDataAsync()
    {
        Vehicles.Clear();
        foreach (var vehicle in await _service.GetVehiclesAsync())
        {
            Vehicles.Add(vehicle);
        }

        Reminders.Clear();
        foreach (var reminder in await _service.GetRemindersAsync())
        {
            Reminders.Add(reminder);
        }

        ServiceCenters.Clear();
        foreach (var center in await _service.GetServiceCentersAsync())
        {
            ServiceCenters.Add(center);
        }

        UpcomingServices.Clear();
        foreach (var record in await _service.GetUpcomingServiceRecordsAsync())
        {
            UpcomingServices.Add(record);
        }

        var report = await _service.GetReportSummaryAsync();
        VehicleCountTextBlock.Text = report.VehicleCount.ToString();
        UpcomingServiceCountTextBlock.Text = report.UpcomingServiceCount.ToString();
        SubscriptionCountTextBlock.Text = report.ActiveServiceCenterCount.ToString();
        SubscriptionRevenueTextBlock.Text = report.TotalSubscriptionRevenue.ToString("C");
        PendingReminderCountTextBlock.Text = report.PendingReminderCount.ToString();
    }

    private async Task ShowDueRemindersAsync()
    {
        var due = Reminders.Where(r => !r.IsSent && r.ReminderDate <= DateTime.Today).ToList();
        if (!due.Any())
        {
            return;
        }

        var messages = due.Select(r => $"{r.Vehicle?.LicensePlate}: {r.Title} on {r.ReminderDate:d}").ToArray();
        MessageBox.Show(string.Join("\n", messages), "Service Reminders Due", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void AddVehicleButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(VehicleMakeTextBox.Text) || string.IsNullOrWhiteSpace(VehicleModelTextBox.Text) || string.IsNullOrWhiteSpace(VehicleLicenseTextBox.Text) || string.IsNullOrWhiteSpace(VehicleOwnerTextBox.Text))
        {
            MessageBox.Show("Please complete all vehicle information.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(VehicleYearTextBox.Text, out var year) || year < 1900 || year > DateTime.Today.Year + 1)
        {
            MessageBox.Show("Enter a valid vehicle year.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var vehicle = new Vehicle
        {
            Make = VehicleMakeTextBox.Text.Trim(),
            Model = VehicleModelTextBox.Text.Trim(),
            Year = year,
            LicensePlate = VehicleLicenseTextBox.Text.Trim(),
            OwnerName = VehicleOwnerTextBox.Text.Trim()
        };

        await _service.AddVehicleAsync(vehicle);
        await LoadDataAsync();
        ClearVehicleForm();
    }

    private void ClearVehicleForm()
    {
        VehicleMakeTextBox.Text = string.Empty;
        VehicleModelTextBox.Text = string.Empty;
        VehicleYearTextBox.Text = string.Empty;
        VehicleLicenseTextBox.Text = string.Empty;
        VehicleOwnerTextBox.Text = string.Empty;
    }

    private async void AddReminderButton_Click(object sender, RoutedEventArgs e)
    {
        if (VehiclesDataGrid.SelectedItem is not Vehicle selectedVehicle)
        {
            MessageBox.Show("Select a vehicle in the Vehicles tab before adding a reminder.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(ReminderTitleTextBox.Text) || string.IsNullOrWhiteSpace(ReminderMessageTextBox.Text) || !ReminderDatePicker.SelectedDate.HasValue)
        {
            MessageBox.Show("Complete the reminder title, message, and date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(ReminderLeadDaysTextBox.Text, out var leadDays))
        {
            MessageBox.Show("Enter a valid number of lead days.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var reminder = new Reminder
        {
            VehicleId = selectedVehicle.Id,
            Title = ReminderTitleTextBox.Text.Trim(),
            Message = ReminderMessageTextBox.Text.Trim(),
            ReminderDate = ReminderDatePicker.SelectedDate.Value,
            CustomLeadDays = leadDays,
            Frequency = ReminderFrequencyComboBox.SelectedItem is ReminderFrequency freq ? freq : ReminderFrequency.OneTime,
            IsSent = false
        };

        await _service.AddReminderAsync(reminder);
        await LoadDataAsync();
        ClearReminderForm();
    }

    private void ClearReminderForm()
    {
        ReminderTitleTextBox.Text = string.Empty;
        ReminderMessageTextBox.Text = string.Empty;
        ReminderDatePicker.SelectedDate = DateTime.Today;
        ReminderLeadDaysTextBox.Text = "3";
        ReminderFrequencyComboBox.SelectedIndex = 0;
    }

    private async void AddServiceCenterButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CenterNameTextBox.Text) || string.IsNullOrWhiteSpace(CenterEmailTextBox.Text))
        {
            MessageBox.Show("Enter a service center name and contact email.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(CenterFeeTextBox.Text, out var fee) || fee < 0)
        {
            MessageBox.Show("Enter a valid monthly fee.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var serviceCenter = new ServiceCenter
        {
            Name = CenterNameTextBox.Text.Trim(),
            ContactEmail = CenterEmailTextBox.Text.Trim(),
            SubscriptionLevel = CenterLevelComboBox.SelectedItem is SubscriptionLevel level ? level : SubscriptionLevel.Basic,
            MonthlyFee = fee,
            NextBillingDate = CenterNextBillingDatePicker.SelectedDate ?? DateTime.Today,
            IsActive = true
        };

        await _service.AddServiceCenterAsync(serviceCenter);
        await LoadDataAsync();
        ClearServiceCenterForm();
    }

    private void ClearServiceCenterForm()
    {
        CenterNameTextBox.Text = string.Empty;
        CenterEmailTextBox.Text = string.Empty;
        CenterFeeTextBox.Text = "99.99";
        CenterNextBillingDatePicker.SelectedDate = DateTime.Today;
        CenterLevelComboBox.SelectedIndex = 0;
    }

    private async void CheckDueRemindersButton_Click(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
        await ShowDueRemindersAsync();
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }
}
