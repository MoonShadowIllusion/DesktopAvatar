using System;
using System.Globalization;
using System.Windows.Data;

namespace DesktopAvatar.View.Converters;

/// <summary>
/// 绑定值等于参数时返回 true，用于把同一个状态与多个固定选项比较（如菜单勾选）。
/// </summary>
public sealed class EqualityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Equals(value, parameter);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
