using System.Globalization;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslNumber : XslInstruction
{
	internal enum NumberLevel
	{
		Single,
		Multiple,
		Any
	}

	internal enum NumberLetterValue
	{
		Alphabetic,
		Traditional
	}

	internal const string ElementName = "number";

	private NumberLevel _level;

	private string _count;

	private string _from;

	private string _value;

	private string _format;

	private string _lang;

	private NumberLetterValue _letterValue;

	private char _groupingSeperator;

	private int _groupingSize;

	internal override XslInstructionType InstructionType => XslInstructionType.Number;

	internal NumberLevel Level => _level;

	internal string Count => _count;

	internal string From => _from;

	internal string Value => _value;

	internal string Format => _format;

	internal string Lang => _lang;

	internal NumberLetterValue LetterValue => _letterValue;

	internal char GroupingSeperator => _groupingSeperator;

	internal int GroupingSize => _groupingSize;

	internal XslNumber(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		NumberFormatInfo numberFormat = CultureInfo.InstalledUICulture.NumberFormat;
		_level = NumberLevel.Single;
		_value = string.Empty;
		_format = "1";
		_lang = string.Empty;
		_letterValue = NumberLetterValue.Alphabetic;
		_groupingSeperator = numberFormat.NumberGroupSeparator[0];
		_groupingSize = numberFormat.NumberGroupSizes[0];
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "number";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "level":
				switch (reader.Value)
				{
				case "single":
					_level = NumberLevel.Single;
					break;
				case "multiple":
					_level = NumberLevel.Single;
					break;
				case "any":
					_level = NumberLevel.Any;
					break;
				default:
					_level = NumberLevel.Single;
					base.Log.Add(ConverterLogId.ConverterXslParseIllegalNumberLevel, base.LogLocation, reader.Value);
					break;
				}
				break;
			case "count":
				_count = reader.Value;
				break;
			case "from":
				_from = reader.Value;
				break;
			case "value":
				_value = reader.Value;
				break;
			case "lang":
				_lang = reader.Value;
				break;
			case "letter-value":
				switch (reader.Value)
				{
				case "alphabetic":
					_letterValue = NumberLetterValue.Alphabetic;
					break;
				case "traditional":
					_letterValue = NumberLetterValue.Traditional;
					break;
				default:
					_letterValue = NumberLetterValue.Alphabetic;
					base.Log.Add(ConverterLogId.ConverterXslParseIllegalNumberLetterValue, base.LogLocation, reader.Value);
					break;
				}
				break;
			case "grouping-seperator":
				_groupingSeperator = XslParser.ParseChar(reader, this, '.');
				break;
			case "grouping-size":
				_groupingSize = XslParser.ParseInt(reader, this, 3);
				if (_groupingSize <= 0)
				{
					base.Log.Add(ConverterLogId.ConverterXslParseIllegalNumberGroupingSize, base.LogLocation, reader.Value);
					_groupingSize = 3;
				}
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
