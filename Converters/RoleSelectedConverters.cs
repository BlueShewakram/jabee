using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace JollibeeApp.Converters
{
    public class RoleBorderColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool isSelected = value is bool b && b;
            
            // Jollibee Primary Red if selected, light gray if not
            var color = isSelected ? Color.FromArgb("#E31837") : Color.FromArgb("#C8C8C8");
            
            if (targetType == typeof(Brush))
            {
                return new SolidColorBrush(color);
            }
            return color;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class RoleBgColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool isSelected = value is bool b && b;
            
            // Very light red if selected, pure white if not
            return isSelected ? Color.FromArgb("#FFEBEE") : Colors.White;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
