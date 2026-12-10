using Attendance_System.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Attendance_System.Views
{
    public partial class LogsView : UserControl
    {
        // Suppresses reloads while Reset clears several filters at once.
        private bool _suspendReload = true;
        // Only the newest request may update the screen.
        private int _request;

        public LogsView()
        {
            InitializeComponent();
            State.Retry += async (s, e) => await ApplyFiltersAsync();
            Loaded += async (s, e) =>
            {
                _suspendReload = false;
                await ApplyFiltersAsync();
            };
        }

        private async Task LoadLogsAsync(DateTime? from, DateTime? to, string? staffFilter, string? statusFilter)
        {
            int request = ++_request;
            LogsGrid.ItemsSource = null;
            CountChip.Visibility = Visibility.Collapsed;
            State.ShowLoading("Loading attendance logs…");

            try
            {
                var logs = await SupabaseService.Instance.GetAttendanceEventsAsync(from, to, staffFilter, statusFilter);
                if (request != _request) return;

                LogsGrid.ItemsSource = logs;
                CountChip.Visibility = Visibility.Visible;
                if (logs.Count == 0)
                    State.ShowMessage("No attendance events", "Taps verified on the terminal will show up here. Try widening the date range.");
                else
                    State.Hide();
            }
            catch (Exception ex)
            {
                if (request != _request) return;
                State.ShowError("Couldn't load attendance logs", ex.Message);
            }
        }

        private async void StatusTab_Checked(object sender, RoutedEventArgs e) => await ApplyFiltersAsync();

        private async void Date_Changed(object? sender, SelectionChangedEventArgs e) => await ApplyFiltersAsync();

        private async void TxtStaffFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                await ApplyFiltersAsync();
        }

        private async void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _suspendReload = true;
            DateFrom.SelectedDate = null;
            DateTo.SelectedDate = null;
            TxtStaffFilter.Clear();
            TabAll.IsChecked = true;
            _suspendReload = false;
            await ApplyFiltersAsync();
        }

        private Task ApplyFiltersAsync()
        {
            if (_suspendReload) return Task.CompletedTask;

            string status = TabIn.IsChecked == true ? "Time In" : TabOut.IsChecked == true ? "Time Out" : "All";
            return LoadLogsAsync(DateFrom.SelectedDate, DateTo.SelectedDate, TxtStaffFilter.Text.Trim(), status);
        }
    }
}
