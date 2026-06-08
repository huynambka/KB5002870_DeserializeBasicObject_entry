using System;
using System.Drawing;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridColor : ICloneable, IDiffable
{
	private byte a;

	private byte r;

	private byte g;

	private byte b;

	[XmlAttribute]
	public byte A
	{
		get
		{
			return a;
		}
		set
		{
			a = value;
		}
	}

	[XmlAttribute]
	public byte R
	{
		get
		{
			return r;
		}
		set
		{
			r = value;
		}
	}

	[XmlAttribute]
	public byte G
	{
		get
		{
			return g;
		}
		set
		{
			g = value;
		}
	}

	[XmlAttribute]
	public byte B
	{
		get
		{
			return b;
		}
		set
		{
			b = value;
		}
	}

	public GridColor()
	{
	}

	public GridColor(GridColor template)
	{
		if (template != null)
		{
			a = template.a;
			r = template.r;
			g = template.g;
			b = template.b;
		}
	}

	public GridColor(byte a, byte r, byte g, byte b)
	{
		this.a = a;
		this.r = r;
		this.g = g;
		this.b = b;
	}

	public GridColor(Color color)
	{
		a = color.A;
		r = color.R;
		g = color.G;
		b = color.B;
	}

	public static GridColor FromString(string colorString)
	{
		Color color = ColorFromString(colorString);
		return new GridColor(color);
	}

	private static Color ColorFromString(string colorString)
	{
		if (colorString == null)
		{
			return default(Color);
		}
		if (colorString.Length == 7 && colorString[0] == '#')
		{
			string str = colorString.Substring(1, 2);
			int red = ParseHexString(str);
			str = colorString.Substring(3, 2);
			int green = ParseHexString(str);
			str = colorString.Substring(5, 2);
			int blue = ParseHexString(str);
			return Color.FromArgb(red, green, blue);
		}
		return Color.FromName(colorString);
	}

	private static int ParseHexString(string str)
	{
		try
		{
			return int.Parse(str, NumberStyles.HexNumber, CultureInfo.CurrentCulture);
		}
		catch
		{
			return 0;
		}
	}

	public Color ToColor()
	{
		return Color.FromArgb(r, g, b);
	}

	public override string ToString()
	{
		return "#" + ByteToHexString(r) + ByteToHexString(g) + ByteToHexString(b);
	}

	private static string ByteToHexString(byte b)
	{
		string text = b.ToString("x", CultureInfo.CurrentCulture);
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		return text;
	}

	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj != null && obj is GridColor)
		{
			GridColor gridColor = (GridColor)obj;
			result = A == gridColor.A && R == gridColor.R && G == gridColor.G && B == gridColor.B;
		}
		return result;
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	public object Clone()
	{
		return new GridColor(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridColor gridColor))
		{
			throw new ArgumentException(Helper.GetString("ExpectingObject_TypeGridColor", Helper.GetCurrentUICulture()), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		if (A != gridColor.A || R != gridColor.R || G != gridColor.G || B != gridColor.B)
		{
			string oldValue2 = string.Format(CultureInfo.CurrentCulture, "#{0}{1}{2}, {3}", ByteToHexString(gridColor.R), ByteToHexString(gridColor.G), ByteToHexString(gridColor.B), ByteToHexString(gridColor.A));
			string newValue = string.Format(CultureInfo.CurrentCulture, "#{0}{1}{2}, {3}", ByteToHexString(R), ByteToHexString(G), ByteToHexString(B), ByteToHexString(A));
			diffCollection.Add(new Diff(Helper.GetString("GridColor_Color", Helper.GetCurrentUICulture()), oldValue2, newValue));
		}
		return diffCollection;
	}
}
