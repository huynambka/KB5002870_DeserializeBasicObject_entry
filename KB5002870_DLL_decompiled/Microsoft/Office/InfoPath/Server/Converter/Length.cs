using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class Length : ICssComponent, ICloneable
{
	internal enum LengthType
	{
		Uninitialized,
		Thin,
		Medium,
		Thick,
		Auto,
		Em,
		Ex,
		Pixel,
		Inch,
		Cm,
		Mm,
		Point,
		Pica,
		Percent
	}

	internal const double PixelsPerPoint = 1.3333333333333333;

	private LengthType _type;

	private double _numberValue = double.NaN;

	internal LengthType Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	internal double Value
	{
		get
		{
			return _numberValue;
		}
		set
		{
			_numberValue = value;
		}
	}

	public bool Initialized => _type != LengthType.Uninitialized;

	public Length()
	{
		_numberValue = double.NaN;
		_type = LengthType.Uninitialized;
	}

	internal Length(double numberValue, LengthType lengthType)
	{
		_numberValue = numberValue;
		_type = lengthType;
	}

	internal Length(Length length)
	{
		_numberValue = length.Value;
		_type = length.Type;
	}

	public void Render(TextWriter writer)
	{
		switch (Type)
		{
		case LengthType.Auto:
			writer.Write("auto");
			break;
		case LengthType.Em:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("em");
			break;
		case LengthType.Ex:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("ex");
			break;
		case LengthType.Pixel:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("px");
			break;
		case LengthType.Inch:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("in");
			break;
		case LengthType.Cm:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("cm");
			break;
		case LengthType.Mm:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("mm");
			break;
		case LengthType.Point:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("pt");
			break;
		case LengthType.Pica:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("pc");
			break;
		case LengthType.Percent:
			writer.Write(_numberValue.ToString(CultureInfo.InvariantCulture));
			writer.Write("%");
			break;
		case LengthType.Thin:
			writer.Write("thin");
			break;
		case LengthType.Medium:
			writer.Write("medium");
			break;
		case LengthType.Thick:
			writer.Write("thick");
			break;
		case LengthType.Uninitialized:
			break;
		}
	}

	internal string Render()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		Render(stringWriter);
		return stringWriter.GetStringBuilder().ToString();
	}

	public void Parse(CssScanner scanner)
	{
		switch (scanner.Kind)
		{
		case CssScanner.LexKind.Identifier:
			switch (scanner.StringValue)
			{
			case "thin":
				_type = LengthType.Thin;
				_numberValue = double.NaN;
				break;
			case "medium":
				_type = LengthType.Medium;
				_numberValue = double.NaN;
				break;
			case "thick":
				_type = LengthType.Thick;
				_numberValue = double.NaN;
				break;
			case "auto":
				_type = LengthType.Auto;
				_numberValue = double.NaN;
				break;
			}
			scanner.NextLex();
			break;
		case CssScanner.LexKind.Number:
			ParseLength(scanner, 1);
			break;
		case CssScanner.LexKind.Plus:
			scanner.NextLex();
			ParseLength(scanner, 1);
			break;
		case CssScanner.LexKind.Minus:
			scanner.NextLex();
			ParseLength(scanner, -1);
			break;
		}
	}

	internal void ParseLength(CssScanner scanner, int factor)
	{
		if (factor != 1 && factor != -1)
		{
			ULS.SendTraceTag(1831887727u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Only 1 and -1 are allowed.", false);
			throw new CssException();
		}
		double numberValue = scanner.NumberValue * (double)factor;
		string unit = string.Empty;
		scanner.NextLex();
		if (scanner.Kind == CssScanner.LexKind.Identifier)
		{
			unit = scanner.StringValue;
		}
		else if (scanner.Kind == CssScanner.LexKind.Percent)
		{
			unit = "%";
		}
		_type = ConvertUnit(unit);
		_numberValue = numberValue;
		scanner.NextLex();
	}

	internal static LengthType ConvertUnit(string unit)
	{
		return unit.ToLowerInvariant() switch
		{
			"auto" => LengthType.Auto, 
			"em" => LengthType.Em, 
			"ex" => LengthType.Ex, 
			"px" => LengthType.Pixel, 
			"in" => LengthType.Inch, 
			"cm" => LengthType.Cm, 
			"mm" => LengthType.Mm, 
			"pt" => LengthType.Point, 
			"pc" => LengthType.Pica, 
			"%" => LengthType.Percent, 
			_ => LengthType.Pixel, 
		};
	}

	public override bool Equals(object obj)
	{
		if (obj is Length length && length.Type == Type)
		{
			if (length.Value != Value)
			{
				if (double.IsNaN(length.Value))
				{
					return double.IsNaN(Value);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _numberValue.GetHashCode() ^ _type.GetHashCode();
	}

	object ICloneable.Clone()
	{
		Length length = new Length();
		length.Type = Type;
		length.Value = Value;
		return length;
	}
}
