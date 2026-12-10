using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Attendance_System.Services;
using Supabase.Gotrue.Exceptions;

namespace Attendance_System
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            await AttemptLoginAsync();
        }

        private async void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                await AttemptLoginAsync();
        }

        private async Task AttemptLoginAsync()
        {
            string email = TxtEmail.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                StatusText.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
                StatusText.Text = "Email and password are required.";
                MessageBox.Show(this, "Email and password are required.", "Sign-In Failed",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnLogin.IsEnabled = false;
            StatusText.Text = "Signing in...";
            StatusText.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondaryBrush");

            try
            {
                var session = await SupabaseService.Instance.SignInAsync(email, password);
                if (session?.AccessToken is null)
                {
                    StatusText.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
                    StatusText.Text = "Invalid email or password.";
                    MessageBox.Show(this, "Invalid email or password.", "Sign-In Failed",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var role = await SupabaseService.Instance.LoadCurrentRoleAsync();
                if (role is null)
                {
                    await SupabaseService.Instance.SignOutAsync();
                    StatusText.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
                    StatusText.Text = "This account has no role assigned.";
                    MessageBox.Show(this, "Your account has no role assigned yet. Ask an admin to set one up.",
                        "Sign-In Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DialogResult = true;
                Close();
            }
            catch (GotrueException)
            {
                // Bad credentials, unconfirmed user, etc. — Supabase Auth rejected the sign-in.
                StatusText.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
                StatusText.Text = "Invalid email or password.";
                MessageBox.Show(this, "Invalid email or password.", "Sign-In Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                // Network/config problems shouldn't be reported as "wrong password".
                StatusText.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
                StatusText.Text = $"Sign-in failed: {ex.Message}";
                MessageBox.Show(this, $"Could not sign in:\n\n{ex.Message}", "Sign-In Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                BtnLogin.IsEnabled = true;
            }
        }
    }
}
