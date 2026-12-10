using System.Windows;
using System.Windows.Controls;

namespace Attendance_System.Views
{
    public partial class GridStatePanel : UserControl
    {
        /// <summary>Raised by the Try again button, shown only with an error.</summary>
        public event EventHandler? Retry;

        public GridStatePanel()
        {
            InitializeComponent();
            Hide();
        }

        public void ShowLoading(string title) => Show(title, "", isError: false, isBusy: true);

        public void ShowMessage(string title, string detail) => Show(title, detail, isError: false, isBusy: false);

        public void ShowError(string title, string detail) => Show(title, detail, isError: true, isBusy: false);

        public void Hide() => Visibility = Visibility.Collapsed;

        private void Show(string title, string detail, bool isError, bool isBusy)
        {
            TxtTitle.Text = title;
            TxtTitle.SetResourceReference(TextBlock.ForegroundProperty, isError ? "DangerBrush" : "TextPrimaryBrush");
            TxtDetail.Text = detail;
            TxtDetail.Visibility = detail.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
            Busy.Visibility = isBusy ? Visibility.Visible : Visibility.Collapsed;
            BtnRetry.Visibility = isError ? Visibility.Visible : Visibility.Collapsed;
            Visibility = Visibility.Visible;
        }

        private void Retry_Click(object sender, RoutedEventArgs e) => Retry?.Invoke(this, EventArgs.Empty);
    }
}
