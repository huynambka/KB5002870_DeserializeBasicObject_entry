using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslText : XslInstruction
{
	internal const string ElementName = "text";

	private string _value;

	private bool _disableOutputEscaping;

	internal override XslInstructionType InstructionType => XslInstructionType.Text;

	internal string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	internal bool DisableOutputEscaping
	{
		get
		{
			return _disableOutputEscaping;
		}
		set
		{
			_disableOutputEscaping = value;
		}
	}

	internal XslText(XmlParsable parentNode)
		: base(ParseChildFilter.HandleAllText, parentNode)
	{
		_value = string.Empty;
	}

	internal XslText(ConverterLog log)
		: base(ParseChildFilter.HandleAllText, log)
	{
		_value = string.Empty;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "text";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			string localName;
			if ((localName = reader.LocalName) != null && localName == "disable-output-escaping")
			{
				_disableOutputEscaping = XslParser.ParseYesNo(reader, this, defaultValue: false);
			}
			else
			{
				base.ParseAttribute(reader);
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}

	internal override void ParseChild(XmlReader reader)
	{
		_value = reader.Value;
	}
}
