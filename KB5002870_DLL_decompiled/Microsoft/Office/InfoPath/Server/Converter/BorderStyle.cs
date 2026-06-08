using System;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class BorderStyle : ICssComponent, ICloneable
{
	internal enum StyleType
	{
		Uninitialized,
		None,
		Hidden,
		Dotted,
		Dashed,
		Solid,
		Double,
		Groove,
		Ridge,
		Inset,
		Outset
	}

	private StyleType _type;

	internal StyleType Type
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

	public bool Initialized => _type != StyleType.Uninitialized;

	public BorderStyle()
	{
		_type = StyleType.Uninitialized;
	}

	internal BorderStyle(StyleType type)
	{
		_type = type;
	}

	public void Render(TextWriter writer)
	{
		switch (Type)
		{
		case StyleType.None:
			writer.Write("none");
			break;
		case StyleType.Hidden:
			writer.Write("hidden");
			break;
		case StyleType.Dotted:
			writer.Write("dotted");
			break;
		case StyleType.Dashed:
			writer.Write("dashed");
			break;
		case StyleType.Solid:
			writer.Write("solid");
			break;
		case StyleType.Double:
			writer.Write("double");
			break;
		case StyleType.Ridge:
			writer.Write("ridge");
			break;
		case StyleType.Groove:
			writer.Write("groove");
			break;
		case StyleType.Inset:
			writer.Write("inset");
			break;
		case StyleType.Outset:
			writer.Write("outset");
			break;
		}
	}

	public void Parse(CssScanner scanner)
	{
		if (scanner.Kind == CssScanner.LexKind.Identifier)
		{
			switch (scanner.StringValue.ToLowerInvariant())
			{
			case "none":
				_type = StyleType.None;
				break;
			case "hidden":
				_type = StyleType.Hidden;
				break;
			case "dotted":
				_type = StyleType.Dotted;
				break;
			case "dashed":
				_type = StyleType.Dashed;
				break;
			case "solid":
				_type = StyleType.Solid;
				break;
			case "double":
				_type = StyleType.Double;
				break;
			case "groove":
				_type = StyleType.Groove;
				break;
			case "ridge":
				_type = StyleType.Ridge;
				break;
			case "inset":
				_type = StyleType.Inset;
				break;
			case "outset":
				_type = StyleType.Outset;
				break;
			}
			scanner.NextLex();
		}
	}

	public override bool Equals(object obj)
	{
		if (obj is BorderStyle borderStyle)
		{
			return borderStyle.Type == Type;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)_type;
	}

	object ICloneable.Clone()
	{
		BorderStyle borderStyle = new BorderStyle();
		borderStyle.Type = Type;
		return borderStyle;
	}
}
