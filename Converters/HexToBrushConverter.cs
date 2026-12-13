using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace GaokaoPoetryPlugin.Converters;

/// <summary>
/// 把设置里的 #RRGGBB / #AARRGGBB 文本转成画刷，用于设置页的颜色预览。
/// 非法或留空时返回 null（预览方块显示为透明）。
/// </summary>
public class HexToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string text && Color.TryParse(text.Trim(), out var color))
            return new SolidColorBrush(color);
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
