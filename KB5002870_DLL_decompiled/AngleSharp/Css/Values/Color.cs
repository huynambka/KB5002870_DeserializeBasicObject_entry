using System;
using System.Runtime.InteropServices;
using AngleSharp.Extensions;

namespace AngleSharp.Css.Values;

[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Pack = 1)]
public struct Color : IEquatable<Color>, IComparable<Color>, IFormattable
{
	public static readonly Color Black = new Color(0, 0, 0);

	public static readonly Color White = new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public static readonly Color Red = new Color(byte.MaxValue, 0, 0);

	public static readonly Color Magenta = new Color(byte.MaxValue, 0, byte.MaxValue);

	public static readonly Color Green = new Color(0, 128, 0);

	public static readonly Color PureGreen = new Color(0, byte.MaxValue, 0);

	public static readonly Color Blue = new Color(0, 0, byte.MaxValue);

	public static readonly Color Transparent = new Color(0, 0, 0, 0);

	[FieldOffset(0)]
	private readonly byte _alpha;

	[FieldOffset(1)]
	private readonly byte _red;

	[FieldOffset(2)]
	private readonly byte _green;

	[FieldOffset(3)]
	private readonly byte _blue;

	[FieldOffset(0)]
	private readonly int _hashcode;

	public int Value => _hashcode;

	public byte A => _alpha;

	public double Alpha => (double)(int)_alpha / 255.0;

	public byte R => _red;

	public byte G => _green;

	public byte B => _blue;

	public Color(byte r, byte g, byte b)
	{
		_hashcode = 0;
		_alpha = byte.MaxValue;
		_red = r;
		_blue = b;
		_green = g;
	}

	public Color(byte r, byte g, byte b, byte a)
	{
		_hashcode = 0;
		_alpha = a;
		_red = r;
		_blue = b;
		_green = g;
	}

	public static Color FromRgba(byte r, byte g, byte b, float a)
	{
		return new Color(r, g, b, Normalize(a));
	}

	public static Color FromRgba(float r, float g, float b, float a)
	{
		return new Color(Normalize(r), Normalize(g), Normalize(b), Normalize(a));
	}

	public static Color FromGray(byte number, float alpha = 1f)
	{
		return new Color(number, number, number, Normalize(alpha));
	}

	public static Color FromGray(float value, float alpha = 1f)
	{
		return FromGray(Normalize(value), alpha);
	}

	public static Color? FromName(string name)
	{
		return Colors.GetColor(name);
	}

	public static Color FromRgb(byte r, byte g, byte b)
	{
		return new Color(r, g, b);
	}

	public static Color FromHex(string color)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 255;
		switch (color.Length)
		{
		case 4:
			num4 = 17 * color[3].FromHex();
			goto case 3;
		case 3:
			num = 17 * color[0].FromHex();
			num2 = 17 * color[1].FromHex();
			num3 = 17 * color[2].FromHex();
			break;
		case 8:
			num4 = 16 * color[6].FromHex() + color[7].FromHex();
			goto case 6;
		case 6:
			num = 16 * color[0].FromHex() + color[1].FromHex();
			num2 = 16 * color[2].FromHex() + color[3].FromHex();
			num3 = 16 * color[4].FromHex() + color[5].FromHex();
			break;
		}
		return new Color((byte)num, (byte)num2, (byte)num3, (byte)num4);
	}

	public static bool TryFromHex(string color, out Color value)
	{
		if (color.Length == 6 || color.Length == 3 || color.Length == 8 || color.Length == 4)
		{
			int num = 0;
			while (true)
			{
				if (num < color.Length)
				{
					if (!color[num].IsHex())
					{
						break;
					}
					num++;
					continue;
				}
				value = FromHex(color);
				return true;
			}
		}
		value = default(Color);
		return false;
	}

	public static Color FromFlexHex(string color)
	{
		int num = Math.Max(color.Length, 3);
		int num2 = num % 3;
		if (num2 != 0)
		{
			num += 3 - num2;
		}
		int num3 = num / 3;
		int num4 = Math.Min(2, num3);
		int num5 = Math.Max(num3 - 8, 0);
		char[] array = new char[num];
		for (int i = 0; i < color.Length; i++)
		{
			array[i] = (color[i].IsHex() ? color[i] : '0');
		}
		for (int j = color.Length; j < num; j++)
		{
			array[j] = '0';
		}
		if (num4 == 1)
		{
			int num6 = array[num5].FromHex();
			int num7 = array[num3 + num5].FromHex();
			int num8 = array[2 * num3 + num5].FromHex();
			return new Color((byte)num6, (byte)num7, (byte)num8);
		}
		int num9 = 16 * array[num5].FromHex() + array[num5 + 1].FromHex();
		int num10 = 16 * array[num3 + num5].FromHex() + array[num3 + num5 + 1].FromHex();
		int num11 = 16 * array[2 * num3 + num5].FromHex() + array[2 * num3 + num5 + 1].FromHex();
		return new Color((byte)num9, (byte)num10, (byte)num11);
	}

	public static Color FromHsl(float h, float s, float l)
	{
		return FromHsla(h, s, l, 1f);
	}

	public static Color FromHsla(float h, float s, float l, float alpha)
	{
		float num = ((l <= 0.5f) ? (l * (s + 1f)) : (l + s - l * s));
		float m = 2f * l - num;
		byte r = Convert(HueToRgb(m, num, h + 1f / 3f));
		byte g = Convert(HueToRgb(m, num, h));
		byte b = Convert(HueToRgb(m, num, h - 1f / 3f));
		return new Color(r, g, b, Normalize(alpha));
	}

	public static Color FromHwb(float h, float w, float b)
	{
		return FromHwba(h, w, b, 1f);
	}

	public static Color FromHwba(float h, float w, float b, float alpha)
	{
		float num = 1f / (w + b);
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (num < 1f)
		{
			w *= num;
			b *= num;
		}
		int num5 = (int)(6f * h);
		float num6 = 6f * h - (float)num5;
		if ((num5 & 1) != 0)
		{
			num6 = 1f - num6;
		}
		float num7 = 1f - b;
		float num8 = w + num6 * (num7 - w);
		switch (num5)
		{
		default:
			num2 = num7;
			num3 = num8;
			num4 = w;
			break;
		case 1:
			num2 = num8;
			num3 = num7;
			num4 = w;
			break;
		case 2:
			num2 = w;
			num3 = num7;
			num4 = num8;
			break;
		case 3:
			num2 = w;
			num3 = num8;
			num4 = num7;
			break;
		case 4:
			num2 = num8;
			num3 = w;
			num4 = num7;
			break;
		case 5:
			num2 = num7;
			num3 = w;
			num4 = num8;
			break;
		}
		return FromRgba(num2, num3, num4, alpha);
	}

	public static bool operator ==(Color a, Color b)
	{
		return a._hashcode == b._hashcode;
	}

	public static bool operator !=(Color a, Color b)
	{
		return a._hashcode != b._hashcode;
	}

	public bool Equals(Color other)
	{
		return _hashcode == other._hashcode;
	}

	public override bool Equals(object obj)
	{
		Color? color = obj as Color?;
		if (color.HasValue)
		{
			return Equals(color.Value);
		}
		return false;
	}

	int IComparable<Color>.CompareTo(Color other)
	{
		return _hashcode - other._hashcode;
	}

	public override int GetHashCode()
	{
		return _hashcode;
	}

	public static Color Mix(Color above, Color below)
	{
		return Mix(above.Alpha, above, below);
	}

	public static Color Mix(double alpha, Color above, Color below)
	{
		double num = 1.0 - alpha;
		double num2 = num * (double)(int)below.R + alpha * (double)(int)above.R;
		double num3 = num * (double)(int)below.G + alpha * (double)(int)above.G;
		double num4 = num * (double)(int)below.B + alpha * (double)(int)above.B;
		return new Color((byte)num2, (byte)num3, (byte)num4);
	}

	private static byte Normalize(float value)
	{
		return (byte)Math.Max(Math.Min(Math.Round(255f * value), 255.0), 0.0);
	}

	private static byte Convert(float value)
	{
		return (byte)Math.Round(255f * value);
	}

	private static float HueToRgb(float m1, float m2, float h)
	{
		if (h < 0f)
		{
			h += 1f;
		}
		else if (h > 1f)
		{
			h -= 1f;
		}
		if (h < 1f / 6f)
		{
			return m1 + (m2 - m1) * h * 6f;
		}
		if ((double)h < 0.5)
		{
			return m2;
		}
		if (h < 2f / 3f)
		{
			return m1 + (m2 - m1) * (2f / 3f - h) * 6f;
		}
		return m1;
	}

	public override string ToString()
	{
		if (_alpha == byte.MaxValue)
		{
			string argument = string.Join(", ", R.ToString(), G.ToString(), B.ToString());
			return FunctionNames.Rgb.CssFunction(argument);
		}
		string argument2 = string.Join(", ", R.ToString(), G.ToString(), B.ToString(), Alpha.ToString());
		return FunctionNames.Rgba.CssFunction(argument2);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (_alpha == byte.MaxValue)
		{
			string argument = string.Join(", ", R.ToString(format, formatProvider), G.ToString(format, formatProvider), B.ToString(format, formatProvider));
			return FunctionNames.Rgb.CssFunction(argument);
		}
		string argument2 = string.Join(", ", R.ToString(format, formatProvider), G.ToString(format, formatProvider), B.ToString(format, formatProvider), Alpha.ToString(format, formatProvider));
		return FunctionNames.Rgba.CssFunction(argument2);
	}
}
