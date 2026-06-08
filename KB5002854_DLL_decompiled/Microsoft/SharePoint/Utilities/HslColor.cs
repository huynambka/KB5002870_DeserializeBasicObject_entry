using System;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
internal struct HslColor
{
	public const int MaxRgb = 255;

	private float hue;

	private float saturation;

	private float luminance;

	private byte alpha;

	public static readonly HslColor Black = new HslColor(2f / 3f, 0f, 0f);

	public static readonly HslColor White = new HslColor(2f / 3f, 0f, 1f);

	public float Hue
	{
		get
		{
			return hue;
		}
		set
		{
			hue = ((value == -1f) ? (-1f) : Math.Min(1f, Math.Max(0f, value)));
		}
	}

	public float Saturation
	{
		get
		{
			return saturation;
		}
		set
		{
			saturation = Math.Min(1f, Math.Max(0f, value));
		}
	}

	public float Luminance
	{
		get
		{
			return luminance;
		}
		set
		{
			luminance = Math.Min(1f, Math.Max(0f, value));
		}
	}

	public HslColor(float hue, float saturation, float luminance)
		: this(hue, saturation, luminance, byte.MaxValue)
	{
	}

	private HslColor(float hue, float saturation, float luminance, byte alpha)
	{
		this.hue = 0f;
		this.saturation = 0f;
		this.luminance = 0f;
		this.alpha = alpha;
		Hue = hue;
		Saturation = saturation;
		Luminance = luminance;
	}

	public Color ToRgbColor()
	{
		float num;
		float num2;
		float num3;
		if (FloatEquals(saturation, 0f))
		{
			num = luminance;
			num2 = luminance;
			num3 = luminance;
		}
		else
		{
			float num4 = ((!(luminance <= 0.5f)) ? (luminance + saturation - luminance * saturation) : (luminance * (1f + saturation)));
			float m = 2f * luminance - num4;
			num = HueToRgb(m, num4, hue + 1f / 3f);
			num2 = HueToRgb(m, num4, hue);
			num3 = HueToRgb(m, num4, hue - 1f / 3f);
		}
		return Color.FromArgb(alpha, (int)(num * 255f), (int)(num2 * 255f), (int)(num3 * 255f));
	}

	private static float HueToRgb(float m1, float m2, float hue)
	{
		if (hue < 0f)
		{
			hue += 1f;
		}
		if (hue > 1f)
		{
			hue -= 1f;
		}
		if (6f * hue < 1f)
		{
			return m1 + (m2 - m1) * hue * 6f;
		}
		if (2f * hue < 1f)
		{
			return m2;
		}
		if (3f * hue < 2f)
		{
			return m1 + (m2 - m1) * (2f / 3f - hue) * 6f;
		}
		return m1;
	}

	public static HslColor FromRgbColor(Color color)
	{
		float num = (float)(int)color.R / 255f;
		float num2 = (float)(int)color.G / 255f;
		float num3 = (float)(int)color.B / 255f;
		float num4 = Math.Max(Math.Max(num, num2), num3);
		float num5 = Math.Min(Math.Min(num, num2), num3);
		float num6 = (num4 + num5) / 2f;
		float num7;
		float num8;
		if (FloatEquals(num4, num5))
		{
			num7 = 0f;
			num8 = -1f;
		}
		else
		{
			float num9 = num4 - num5;
			float num10 = num4 + num5;
			num7 = ((!(num6 <= 0.5f)) ? (num9 / (2f - num10)) : (num9 / num10));
			float num11 = (num4 - num) * (1f / 6f) / num9;
			float num12 = (num4 - num2) * (1f / 6f) / num9;
			float num13 = (num4 - num3) * (1f / 6f) / num9;
			num8 = (FloatEquals(num, num4) ? (num13 - num12) : ((!FloatEquals(num2, num4)) ? (2f / 3f + num12 - num11) : (1f / 3f + num11 - num13)));
			if (num8 < 0f)
			{
				num8 += 1f;
			}
			if (num8 > 1f)
			{
				num8 -= 1f;
			}
		}
		return new HslColor(num8, num7, num6, color.A);
	}

	public static bool FloatEquals(float n1, float n2)
	{
		return Math.Abs(n1 - n2) < 3E-45f;
	}

	public static int GetLuminance(Color color)
	{
		return (color.R * 13927 + color.G * 46885 + color.B * 4725) / 65536;
	}

	public void Lighten(float factor)
	{
		Luminance = Luminance * factor + (1f - factor);
	}

	public void Darken(float factor)
	{
		Luminance *= factor;
	}
}
