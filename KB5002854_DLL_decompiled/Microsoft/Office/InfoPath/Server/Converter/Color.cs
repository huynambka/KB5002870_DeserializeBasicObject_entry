using System;
using System.Drawing;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class Color : ICssComponent, ICloneable
{
	private System.Drawing.Color? _color;

	public bool Initialized => !Nullable.Equals(_color, null);

	internal System.Drawing.Color? InternalColor
	{
		get
		{
			return _color;
		}
		set
		{
			_color = value;
		}
	}

	public Color()
	{
		_color = null;
	}

	internal Color(System.Drawing.Color color)
	{
		_color = color;
	}

	public override string ToString()
	{
		if (!Nullable.Equals(_color, null))
		{
			return _color.Value.ToString();
		}
		return "";
	}

	public void Render(TextWriter writer)
	{
		if (Nullable.Equals(_color, null))
		{
			return;
		}
		System.Drawing.Color value = _color.Value;
		if (value.IsNamedColor)
		{
			writer.Write(value.Name.ToLowerInvariant());
			return;
		}
		writer.Write('#');
		string text = Convert.ToString(value.R, 16);
		string text2 = Convert.ToString(value.G, 16);
		string text3 = Convert.ToString(value.B, 16);
		if (text.Length == 1)
		{
			text = "0" + text;
		}
		if (text2.Length == 1)
		{
			text2 = "0" + text2;
		}
		if (text3.Length == 1)
		{
			text3 = "0" + text3;
		}
		if (text[0] == text[1] && text2[0] == text2[1] && text3[0] == text3[1])
		{
			writer.Write(text[0]);
			writer.Write(text2[0]);
			writer.Write(text3[0]);
		}
		else
		{
			writer.Write(text);
			writer.Write(text2);
			writer.Write(text3);
		}
	}

	public void Parse(CssScanner scanner)
	{
		switch (scanner.Kind)
		{
		case CssScanner.LexKind.Hash:
			scanner.NextLex();
			_color = ParseHexColorValue(scanner);
			break;
		case CssScanner.LexKind.Identifier:
			if (scanner.CanBeFunction && scanner.StringValue == "rgb")
			{
				_color = ParseRgbFunction(scanner);
			}
			else
			{
				System.Drawing.Color value = System.Drawing.Color.FromName(scanner.StringValue);
				if (value.IsKnownColor)
				{
					_color = value;
				}
				else
				{
					_color = null;
				}
			}
			scanner.NextLex();
			break;
		default:
			CssStyle.SkipToEndOfRuleSet(scanner);
			break;
		}
	}

	internal static System.Drawing.Color? ParseHexColorValue(CssScanner scanner)
	{
		bool flag = false;
		string text = string.Empty;
		while (((!flag || !scanner.SkippedWhiteSpace) && scanner.Kind == CssScanner.LexKind.Number) || scanner.Kind == CssScanner.LexKind.Identifier)
		{
			flag = true;
			text += scanner.StringValue;
			scanner.NextLex();
		}
		if (text.Length == 3)
		{
			char[] array = new char[6];
			array[5] = text[2];
			array[4] = text[2];
			array[3] = text[1];
			array[2] = text[1];
			array[1] = text[0];
			array[0] = text[0];
			text = new string(array);
		}
		else if (text.Length != 6)
		{
			return null;
		}
		for (int i = 0; i < text.Length; i++)
		{
			if (!IsHexChar(text[i]))
			{
				return null;
			}
		}
		return System.Drawing.Color.FromArgb(Convert.ToInt32(text, 16));
	}

	private static bool IsHexChar(char value)
	{
		if ((value < '0' || value > '9') && (value < 'a' || value > 'f'))
		{
			if (value >= 'A')
			{
				return value <= 'F';
			}
			return false;
		}
		return true;
	}

	internal static System.Drawing.Color? ParseRgbFunction(CssScanner scanner)
	{
		System.Drawing.Color? result = null;
		scanner.NextLex();
		scanner.NextLex();
		int? n = ParseColorValue(scanner, lastValue: false);
		if (!Nullable.Equals(n, null))
		{
			int? n2 = ParseColorValue(scanner, lastValue: false);
			if (!Nullable.Equals(n2, null))
			{
				int? n3 = ParseColorValue(scanner, lastValue: true);
				if (!Nullable.Equals(n3, null))
				{
					result = System.Drawing.Color.FromArgb(n.Value, n2.Value, n3.Value);
				}
			}
		}
		return result;
	}

	internal static int? ParseColorValue(CssScanner scanner, bool lastValue)
	{
		int? num = null;
		double num2 = double.NaN;
		switch (scanner.Kind)
		{
		case CssScanner.LexKind.Number:
			num2 = ParseNumber(scanner, 1);
			break;
		case CssScanner.LexKind.Plus:
			scanner.NextLex();
			num2 = ParseNumber(scanner, 1);
			break;
		case CssScanner.LexKind.Minus:
			scanner.NextLex();
			num2 = ParseNumber(scanner, -1);
			break;
		default:
			CssStyle.SkipToEndOfRuleSet(scanner);
			return null;
		}
		if (double.IsNaN(num2))
		{
			CssStyle.SkipToEndOfRuleSet(scanner);
			return null;
		}
		if (scanner.Kind == CssScanner.LexKind.Percent)
		{
			num = Math.Max(Math.Min((int)(255.0 * num2 / 100.0), 255), 0);
			scanner.NextLex();
		}
		else
		{
			num = Math.Max(Math.Min((int)num2, 255), 0);
		}
		if ((!lastValue && scanner.Kind == CssScanner.LexKind.Comma) || (lastValue && scanner.Kind == CssScanner.LexKind.RParens))
		{
			scanner.NextLex();
			return num;
		}
		CssStyle.SkipToEndOfRuleSet(scanner);
		return null;
	}

	internal static double ParseNumber(CssScanner scanner, int factor)
	{
		if (factor != 1 && factor != -1)
		{
			ULS.SendTraceTag(1831887473u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Only 1 and -1 are allowed.", false);
			throw new CssException();
		}
		if (scanner.Kind == CssScanner.LexKind.Number)
		{
			double result = scanner.NumberValue * (double)factor;
			scanner.NextLex();
			return result;
		}
		return double.NaN;
	}

	public override bool Equals(object obj)
	{
		Color color = obj as Color;
		if (obj == null)
		{
			return false;
		}
		return Nullable.Equals(InternalColor, color.InternalColor);
	}

	public override int GetHashCode()
	{
		if (Nullable.Equals(InternalColor, null))
		{
			return InternalColor.GetHashCode();
		}
		return 0;
	}

	object ICloneable.Clone()
	{
		Color color = new Color();
		color.InternalColor = InternalColor;
		return color;
	}
}
