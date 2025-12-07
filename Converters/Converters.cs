using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using FirewallEye.Models;

namespace FirewallEye.Converters
{
    /// <summary>
    /// Boolean을 Visibility로 변환
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool invert = parameter?.ToString() == "Invert";
            bool boolValue = value is bool b && b;

            if (invert)
                boolValue = !boolValue;

            return boolValue ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool invert = parameter?.ToString() == "Invert";
            bool isVisible = value is Visibility v && v == Visibility.Visible;

            return invert ? !isVisible : isVisible;
        }
    }

    /// <summary>
    /// 규칙 상태에 따른 색상 변환
    /// </summary>
    public class EnabledToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool enabled = value is bool b && b;
            return enabled
                ? new SolidColorBrush(Color.FromRgb(76, 175, 80))  // Green
                : new SolidColorBrush(Color.FromRgb(158, 158, 158)); // Gray
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 규칙 동작에 따른 색상 변환
    /// </summary>
    public class ActionToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is RuleAction action)
            {
                return action == RuleAction.Allow
                    ? new SolidColorBrush(Color.FromRgb(76, 175, 80))  // Green
                    : new SolidColorBrush(Color.FromRgb(244, 67, 54)); // Red
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 위험도에 따른 색상 변환
    /// </summary>
    public class RiskLevelToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is RiskLevel level)
            {
                switch (level)
                {
                    case RiskLevel.Critical:
                        return new SolidColorBrush(Color.FromRgb(183, 28, 28));  // Dark Red
                    case RiskLevel.High:
                        return new SolidColorBrush(Color.FromRgb(244, 67, 54));  // Red
                    case RiskLevel.Medium:
                        return new SolidColorBrush(Color.FromRgb(255, 152, 0));  // Orange
                    case RiskLevel.Low:
                        return new SolidColorBrush(Color.FromRgb(255, 193, 7));  // Yellow
                    default:
                        return new SolidColorBrush(Color.FromRgb(76, 175, 80));  // Green
                }
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 위험도에 따른 아이콘 변환
    /// </summary>
    public class RiskLevelToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is RiskLevel level)
            {
                switch (level)
                {
                    case RiskLevel.Critical:
                    case RiskLevel.High:
                        return "⚠️";
                    case RiskLevel.Medium:
                        return "⚡";
                    case RiskLevel.Low:
                        return "ℹ️";
                    default:
                        return "✅";
                }
            }
            return "•";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 보안 점수에 따른 색상 변환
    /// </summary>
    public class ScoreToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int score)
            {
                if (score >= 90)
                    return new SolidColorBrush(Color.FromRgb(76, 175, 80));   // Green
                if (score >= 70)
                    return new SolidColorBrush(Color.FromRgb(139, 195, 74)); // Light Green
                if (score >= 50)
                    return new SolidColorBrush(Color.FromRgb(255, 152, 0));  // Orange
                return new SolidColorBrush(Color.FromRgb(244, 67, 54));      // Red
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Null 체크하여 Visibility 변환
    /// </summary>
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool invert = parameter?.ToString() == "Invert";
            bool isNull = value == null;

            if (invert)
                isNull = !isNull;

            return isNull ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 방향에 따른 화살표 변환
    /// </summary>
    public class DirectionToArrowConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is RuleDirection direction)
            {
                return direction == RuleDirection.Inbound ? "⬇" : "⬆";
            }
            return "•";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// IP 제한 상태에 따른 아이콘 변환
    /// </summary>
    public class RemoteAddressToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string address)
            {
                if (string.IsNullOrEmpty(address) || address == "*")
                    return "🌐"; // 전체 허용
                return "🔒"; // 제한됨
            }
            return "•";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
