using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal struct Color
{
	private const string EmptyColorString = "No Color";

	private const uint AlphaMask = 4278190080u;

	private const uint RgbMask = 16777215u;

	private const byte AlphaShift = 24;

	private const byte RedShift = 16;

	private const byte GreenShift = 8;

	private const byte BlueShift = 0;

	public static readonly Color Empty = new Color(MakeArgb(0, 0, 0, 0));

	private readonly int value;

	public byte R => checked((byte)((value >> 16) & 0xFF));

	public byte G => checked((byte)((value >> 8) & 0xFF));

	public byte B => checked((byte)(value & 0xFF));

	private Color(int value)
	{
		this.value = value;
	}

	public static Color FromArgb(int argb)
	{
		return new Color(argb);
	}

	public static Color FromRgb(int rgb)
	{
		return new Color(-16777216 | rgb);
	}

	public static Color FromArgb(int alpha, int red, int green, int blue)
	{
		ArgumentHelper.CheckByte(alpha, "alpha");
		ArgumentHelper.CheckByte(red, "red");
		ArgumentHelper.CheckByte(green, "green");
		ArgumentHelper.CheckByte(blue, "blue");
		return new Color(checked(MakeArgb((byte)alpha, (byte)red, (byte)green, (byte)blue)));
	}

	public static Color FromRgb(int red, int green, int blue)
	{
		ArgumentHelper.CheckByte(red, "red");
		ArgumentHelper.CheckByte(green, "green");
		ArgumentHelper.CheckByte(blue, "blue");
		return FromArgb(checked(MakeArgb(byte.MaxValue, (byte)red, (byte)green, (byte)blue)));
	}

	public static bool TryParse(string str, out Color color)
	{
		if (str[0] == '#' && str.Length == 7 && int.TryParse(str.Substring(1), NumberStyles.AllowHexSpecifier, NumberFormatInfo.InvariantInfo, out var result))
		{
			color = FromRgb(result);
			return true;
		}
		color = Empty;
		return false;
	}

	public static bool TryParseWithoutPrefix(string str, out Color color)
	{
		if (str.Length == 6 && int.TryParse(str, NumberStyles.AllowHexSpecifier, NumberFormatInfo.InvariantInfo, out var result))
		{
			color = FromRgb(result);
			return true;
		}
		color = Empty;
		return false;
	}

	public static Color GetColorFromString(string rgbString)
	{
		Color color = Empty;
		if (TryParse(rgbString, out color))
		{
			return color;
		}
		return color;
	}

	public int ToInt32()
	{
		return value;
	}

	public override string ToString()
	{
		if (Equals(Empty))
		{
			return "No Color";
		}
		return string.Format(CultureInfo.InvariantCulture, "#{0:x2}{1:x2}{2:x2}", new object[3] { R, G, B });
	}

	public bool Equals(Color color)
	{
		return value == color.value;
	}

	private static int MakeArgb(byte alpha, byte red, byte green, byte blue)
	{
		return (alpha << 24) | (red << 16) | (green << 8) | blue;
	}
}
