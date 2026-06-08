using System;

namespace Microsoft.Office.Visio.Server.Model;

internal static class ColorHelper
{
	internal static FormulaToken HSLDiff(EntryContext context, FormulaToken tokRGB1, FormulaToken tokRGB2, HSLSelectors hslsel)
	{
		int[] array = new int[3];
		int[] array2 = new int[3];
		Color value = TColor.ColorFromToken(tokRGB1, context).Value;
		Color value2 = TColor.ColorFromToken(tokRGB2, context).Value;
		RGBtoHSL(value.R, value.G, value.B, out array[0], out array[1], out array[2]);
		RGBtoHSL(value2.R, value2.G, value2.B, out array2[0], out array2[1], out array2[2]);
		checked
		{
			return new TDouble(array[unchecked((int)hslsel)] - array2[unchecked((int)hslsel)]);
		}
	}

	internal static void RGBtoHSL(int red, int green, int blue, out int hue, out int sat, out int lum)
	{
		int num = ((red > green && red > blue) ? red : ((green > blue) ? green : blue));
		int num2 = ((red < green && red < blue) ? red : ((green < blue) ? green : blue));
		lum = checked((num + num2) * 240 + 255) / 510;
		if (num == num2)
		{
			sat = 0;
			hue = 0;
			return;
		}
		int num3;
		int num4;
		checked
		{
			num3 = num - num2;
			num4 = num + num2;
		}
		if (lum <= 120)
		{
			sat = checked(num3 * 240 + unchecked(num4 / 2)) / num4;
		}
		else
		{
			sat = checked(num3 * 240 + unchecked(checked(510 - num4) / 2)) / checked(510 - num4);
		}
		checked
		{
			int num5;
			int num6;
			if (red == num)
			{
				num5 = green - blue;
				num6 = 0;
			}
			else if (green == num)
			{
				num5 = blue - red;
				num6 = 80;
			}
			else
			{
				num5 = red - green;
				num6 = 160;
			}
			int num7 = unchecked(num3 / 2);
			if (num7 != 0)
			{
				num7--;
			}
			if (num5 < 0)
			{
				num7 = -num7;
			}
			hue = num6 + unchecked(checked(num5 * 40 + num7) / num3);
			if (hue < 0)
			{
				hue += 240;
			}
			else if (hue >= 240)
			{
				hue -= 240;
			}
		}
	}

	internal static FormulaToken GetHSL(EntryContext context, FormulaToken tokRGB, HSLSelectors hslsel)
	{
		Color value = TColor.ColorFromToken(tokRGB, context).Value;
		RGBtoHSL(value.R, value.G, value.B, out var hue, out var sat, out var lum);
		return new TDouble(hslsel switch
		{
			HSLSelectors.Hue => hue, 
			HSLSelectors.Sat => sat, 
			_ => lum, 
		});
	}

	internal static Color MsoTint(Color color, int percent)
	{
		Color color2 = color;
		percent = Bound(percent, 0, 100);
		switch (percent)
		{
		case 0:
			return color2;
		case 100:
			return Color.FromRgb(255, 255, 255);
		default:
		{
			percent = checked(100 - percent);
			MsoConvertRgbToHsl(color2, out var hue, out var sat, out var lum);
			lum *= (float)percent / 100f;
			lum += 1f - (float)percent / 100f;
			MsoConvertFromHslToRgb(hue, sat, lum, out color2);
			return color2;
		}
		}
	}

	internal static Color MsoShade(Color color, int percent)
	{
		Color color2 = color;
		percent = Bound(percent, 0, 100);
		switch (percent)
		{
		case 0:
			return color2;
		case 100:
			return Color.FromRgb(0, 0, 0);
		default:
		{
			percent = checked(100 - percent);
			MsoConvertRgbToHsl(color2, out var hue, out var sat, out var lum);
			lum *= (float)percent / 100f;
			MsoConvertFromHslToRgb(hue, sat, lum, out color2);
			return color2;
		}
		}
	}

	internal static Color ArtTint(Color color, double value)
	{
		value = Bound(value, 0.0, 1.0);
		double num = 1.0 - value;
		ConvertColorToArtScRGB(color, out var r, out var g, out var b);
		if (num > 0.0)
		{
			r = r * (1.0 - num) + num;
			g = g * (1.0 - num) + num;
			b = b * (1.0 - num) + num;
		}
		else
		{
			r *= 1.0 + num;
			g *= 1.0 + num;
			b *= 1.0 + num;
		}
		return ConvertArtScRGBToColor(r, g, b);
	}

	internal static Color ArtShade(Color color, double value)
	{
		value = Bound(value, 0.0, 1.0);
		double num = value;
		ConvertColorToArtScRGB(color, out var r, out var g, out var b);
		r = Bound(r * num, 0.0, 1.0);
		g = Bound(g * num, 0.0, 1.0);
		b = Bound(b * num, 0.0, 1.0);
		return ConvertArtScRGBToColor(r, g, b);
	}

	internal static Color SatMod(Color color, float satMod)
	{
		Color color2 = color;
		MsoConvertRgbToHsl(color2, out var hue, out var sat, out var lum);
		sat *= satMod;
		MsoConvertFromHslToRgb(hue, sat, lum, out color2);
		return color2;
	}

	internal static Color LumMod(Color color, float lumMod)
	{
		Color color2 = color;
		MsoConvertRgbToHsl(color2, out var hue, out var sat, out var lum);
		lum *= lumMod;
		MsoConvertFromHslToRgb(hue, sat, lum, out color2);
		return color2;
	}

	internal static Color SatOff(Color color, float satOff)
	{
		Color color2 = color;
		MsoConvertRgbToHsl(color2, out var hue, out var sat, out var lum);
		sat = Math.Min(sat + satOff, 1f);
		MsoConvertFromHslToRgb(hue, sat, lum, out color2);
		return color2;
	}

	internal static Color LumOff(Color color, float lumOff)
	{
		Color color2 = color;
		MsoConvertRgbToHsl(color2, out var hue, out var sat, out var lum);
		lum = Math.Min(lum + lumOff, 1f);
		MsoConvertFromHslToRgb(hue, sat, lum, out color2);
		return color2;
	}

	internal static void MsoConvertRgbToHsl(Color color, out float hue, out float sat, out float lum)
	{
		float num = (float)(int)color.R / 255f;
		float num2 = (float)(int)color.G / 255f;
		float num3 = (float)(int)color.B / 255f;
		float num4 = Math.Max(Math.Max(num, num2), num3);
		float num5 = Math.Min(Math.Min(num, num2), num3);
		lum = (num4 + num5) / 2f;
		if (MathHelper.MsoIsEqual(num4, num5))
		{
			sat = 0f;
			hue = -1f;
			return;
		}
		float num6 = num4 - num5;
		float num7 = num4 + num5;
		if (lum <= 0.5f)
		{
			sat = num6 / num7;
		}
		else
		{
			sat = num6 / (2f - num7);
		}
		float num8 = (num4 - num) * (1f / 6f) / num6;
		float num9 = (num4 - num2) * (1f / 6f) / num6;
		float num10 = (num4 - num3) * (1f / 6f) / num6;
		if (MathHelper.MsoIsEqual(num, num4))
		{
			hue = num10 - num9;
		}
		else if (MathHelper.MsoIsEqual(num2, num4))
		{
			hue = 1f / 3f + num8 - num10;
		}
		else
		{
			hue = 2f / 3f + num9 - num8;
		}
		if (hue < 0f)
		{
			hue += 1f;
		}
		else if (hue > 1f)
		{
			hue -= 1f;
		}
	}

	internal static void MsoConvertFromHslToRgb(float hue, float sat, float lum, out Color color)
	{
		float val;
		float val2;
		float val3;
		if (sat == 0f)
		{
			val = (val2 = (val3 = lum));
		}
		else
		{
			float num = ((!(lum <= 0.5f)) ? (lum + sat - lum * sat) : (lum * (1f + sat)));
			float n = 2f * lum - num;
			val = MsoRgbFromHue(n, num, hue + 1f / 3f);
			val2 = MsoRgbFromHue(n, num, hue);
			val3 = MsoRgbFromHue(n, num, hue - 1f / 3f);
		}
		val = Math.Max(Math.Min(val, 1f), 0f);
		val2 = Math.Max(Math.Min(val2, 1f), 0f);
		val3 = Math.Max(Math.Min(val3, 1f), 0f);
		color = checked(Color.FromRgb((int)(val * 255f), (int)(val2 * 255f), (int)(val3 * 255f)));
	}

	internal static float MsoRgbFromHue(float n1, float n2, float hue)
	{
		float result = n1;
		if (hue < 0f)
		{
			hue += 1f;
		}
		else if (hue > 1f)
		{
			hue -= 1f;
		}
		if (hue < 1f / 6f)
		{
			result = n1 + (n2 - n1) * hue * 6f;
		}
		else if (hue < 0.5f)
		{
			result = n2;
		}
		else if (hue < 2f / 3f)
		{
			result = n1 + (n2 - n1) * (2f / 3f - hue) * 6f;
		}
		return result;
	}

	private static Color ConvertArtScRGBToColor(double r, double g, double b)
	{
		r = ScaledRGBToRGB(r) * 255.0;
		g = ScaledRGBToRGB(g) * 255.0;
		b = ScaledRGBToRGB(b) * 255.0;
		return Color.FromRgb((byte)r, (byte)g, (byte)b);
	}

	private static void ConvertColorToArtScRGB(Color color, out double r, out double g, out double b)
	{
		r = RGBToScaledRGB((double)(int)color.R / 255.0);
		g = RGBToScaledRGB((double)(int)color.G / 255.0);
		b = RGBToScaledRGB((double)(int)color.B / 255.0);
	}

	private static double RGBToScaledRGB(double value)
	{
		if (value < 0.0)
		{
			return 0.0;
		}
		if (value <= 0.04045)
		{
			return value / 12.92;
		}
		if (value <= 1.0)
		{
			return Math.Pow((value + 0.055) / 1.055, 2.4);
		}
		return 1.0;
	}

	private static double ScaledRGBToRGB(double value)
	{
		if (value < 0.0)
		{
			return 0.0;
		}
		if (value <= 0.0031308)
		{
			return value * 12.92;
		}
		if (value < 1.0)
		{
			return 1.0549999475479126 * Math.Pow(value, 5.0 / 12.0) - 0.055;
		}
		return 1.0;
	}

	private static double Bound(double value, double min, double max)
	{
		return Math.Max(min, Math.Min(value, max));
	}

	private static int Bound(int value, int min, int max)
	{
		return Math.Max(min, Math.Min(value, max));
	}
}
