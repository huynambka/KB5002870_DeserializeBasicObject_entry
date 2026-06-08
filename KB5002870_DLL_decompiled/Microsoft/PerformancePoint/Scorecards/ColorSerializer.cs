using System;
using System.Drawing;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

public static class ColorSerializer
{
	public enum ColorFormat
	{
		NamedColor,
		ARGBColor
	}

	public static string Serialize(Color color)
	{
		if (color.IsEmpty)
		{
			throw new ArgumentNullException("color", Helper.GetString("ColorMustBeInitialized", Helper.GetCurrentUICulture()));
		}
		if (color.IsNamedColor)
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}:{1}", new object[2]
			{
				ColorFormat.NamedColor,
				color.Name
			});
		}
		return string.Format(CultureInfo.CurrentCulture, "{0}:{1}:{2}:{3}:{4}", ColorFormat.ARGBColor, color.A, color.R, color.G, color.B);
	}

	public static Color Deserialize(string color)
	{
		if (string.IsNullOrEmpty(color))
		{
			throw new ArgumentException(Helper.GetString("InvalidColorParameter", Helper.GetCurrentUICulture()), "color");
		}
		string[] array = color.Split(':');
		switch ((ColorFormat)Enum.Parse(typeof(ColorFormat), array[0], ignoreCase: true))
		{
		case ColorFormat.NamedColor:
			return Color.FromName(array[1]);
		case ColorFormat.ARGBColor:
		{
			byte alpha = byte.Parse(array[1], CultureInfo.CurrentCulture);
			byte red = byte.Parse(array[2], CultureInfo.CurrentCulture);
			byte green = byte.Parse(array[3], CultureInfo.CurrentCulture);
			byte blue = byte.Parse(array[4], CultureInfo.CurrentCulture);
			return Color.FromArgb(alpha, red, green, blue);
		}
		default:
			return Color.Empty;
		}
	}
}
