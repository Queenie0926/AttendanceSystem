using System.ComponentModel;
using System.Windows;

namespace Attendance_System.Helpers
{
    /// <summary>Lays the High Contrast colours over the theme while Windows has High Contrast on.</summary>
    public static class ThemeManager
    {
        private static ResourceDictionary? _highContrast;

        public static void Register()
        {
            SystemParameters.StaticPropertyChanged += OnSystemParameterChanged;
            Apply(SystemParameters.HighContrast);
        }

        public static void Apply(bool highContrast)
        {
            var merged = Application.Current.Resources.MergedDictionaries;

            if (highContrast && _highContrast is null)
            {
                _highContrast = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Attendance System;component/Theme/HighContrast.xaml"),
                };
                merged.Add(_highContrast);   // last one wins
            }
            else if (!highContrast && _highContrast is not null)
            {
                merged.Remove(_highContrast);
                _highContrast = null;
            }
        }

        private static void OnSystemParameterChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SystemParameters.HighContrast))
                Application.Current.Dispatcher.Invoke(() => Apply(SystemParameters.HighContrast));
        }
    }
}
