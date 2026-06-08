using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslDecimalFormat : XslInstruction
{
	internal const string ElementName = "decimal-format";

	private XmlQualifiedName _name;

	private char _decimalSeparator;

	private char _groupingSeperator;

	private string _infinity;

	private char _minusSign;

	private string _nan;

	private char _percent;

	private char _perMille;

	private char _zeroDigit;

	private char _digit;

	private char _patternSeperator;

	internal override XslInstructionType InstructionType => XslInstructionType.DecimalFormat;

	internal XmlQualifiedName Name => _name;

	internal char DecimalSeparator => _decimalSeparator;

	internal char GroupingSeperator => _groupingSeperator;

	internal string Infinity => _infinity;

	internal char MinusSign => _minusSign;

	internal string NaN => _nan;

	internal char Percent => _percent;

	internal char PerMille => _perMille;

	internal char ZeroDigit => _zeroDigit;

	internal char Digit => _digit;

	internal char PatternSeperator => _patternSeperator;

	internal XslDecimalFormat(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		_name = XmlQualifiedName.Empty;
		_decimalSeparator = '.';
		_groupingSeperator = ',';
		_infinity = "Infinity";
		_minusSign = '-';
		_nan = "NaN";
		_percent = '%';
		_perMille = '‰';
		_zeroDigit = '0';
		_digit = '#';
		_patternSeperator = ';';
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "decimal-format";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "name":
				_name = XslParser.ParseQualifiedName(reader, this);
				break;
			case "decimal-seperator":
				_decimalSeparator = XslParser.ParseChar(reader, this, '.');
				break;
			case "grouping-seperator":
				_groupingSeperator = XslParser.ParseChar(reader, this, ',');
				break;
			case "infinity":
				_infinity = reader.Value;
				break;
			case "minus-sign":
				_minusSign = XslParser.ParseChar(reader, this, '-');
				break;
			case "NaN":
				_nan = reader.Value;
				break;
			case "percent":
				_percent = XslParser.ParseChar(reader, this, '%');
				break;
			case "per-mille":
				_perMille = XslParser.ParseChar(reader, this, '‰');
				break;
			case "zero-digit":
				_zeroDigit = XslParser.ParseChar(reader, this, '0');
				break;
			case "digit":
				_patternSeperator = XslParser.ParseChar(reader, this, '#');
				break;
			case "pattern-separator":
				_patternSeperator = XslParser.ParseChar(reader, this, ';');
				break;
			default:
				base.ParseAttribute(reader);
				break;
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}
}
