using Attendance_System.Data.Entities;
using Attendance_System.Models;
using Attendance_System.Services;
using System.Windows;
using System.Windows.Controls;

namespace Attendance_System.Views
{
    /// <summary>Admin-only: edit names and roles in the profiles table.</summary>
    public partial class UsersView : UserControl
    {
        public string[] RoleOptions => UserRoles.All;

        private readonly string _roleHelp;

        public UsersView()
        {
            InitializeComponent();
            _roleHelp = StatusText.Text;
            State.Retry += async (s, e) => await LoadUsersAsync();
            Loaded += async (s, e) => await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            // A refresh keeps the current rows on screen until new ones arrive,
            // so a failed refresh doesn't throw away unsaved edits.
            bool hasRows = UsersGrid.HasItems;
            BtnRefresh.IsEnabled = false;
            StatusText.Text = hasRows ? "Refreshing…" : _roleHelp;
            StatusText.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondaryBrush");
            if (!hasRows) State.ShowLoading("Loading users…");

            try
            {
                var users = await SupabaseService.Instance.GetProfilesAsync();
                UsersGrid.ItemsSource = users;
                CountChip.Visibility = Visibility.Visible;
                StatusText.Text = _roleHelp;
                if (users.Count == 0)
                    State.ShowMessage("No users", "Accounts added in Supabase get a profile automatically.");
                else
                    State.Hide();
            }
            catch (Exception ex)
            {
                if (hasRows)
                {
                    StatusText.Text = $"Couldn't refresh, so this is the last loaded list: {ex.Message}";
                    StatusText.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
                }
                else
                {
                    StatusText.Text = _roleHelp;
                    State.ShowError("Couldn't load users", ex.Message);
                }
            }
            finally
            {
                BtnRefresh.IsEnabled = true;
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e) => await LoadUsersAsync();

        private async void SaveRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: UserProfileRecord user } button) return;

            button.IsEnabled = false;
            try
            {
                await SupabaseService.Instance.UpdateProfileAsync(user.Id, user.FullName, user.Role);
                user.MarkSaved();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Couldn't save {user.Email}:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                button.IsEnabled = user.IsDirty;
            }
        }
    }
}
