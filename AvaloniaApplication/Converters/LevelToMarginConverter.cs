using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication.Converters
{
    public class LevelToMarginConverter : IMultiValueConverter
    {
        // Параметры отступов для всех уровней
        private const double LevelIndent = 25;      // Базовый отступ на один уровень вложенности (слева)
        private const double TopMargin = 5;            // Отступ сверху для каждой ноды 
        private const double BottomMargin = -5;         // Отступ снизу для каждой ноды 

        public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values?.FirstOrDefault() is int level)
            {
                // Отступ слева увеличивается с каждым уровнем
                double left = level * LevelIndent;

                return new Thickness(left, TopMargin, 0, BottomMargin);
            }

            // Для корневого элемента (level = 0)
            return new Thickness(0, TopMargin, 0, BottomMargin);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
