using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslKey : XslInstruction
{
	internal const string ElementName = "key";

	private XmlQualifiedName _name;

	private string _match;

	private string _use;

	internal override XslInstructionType InstructionType => XslInstructionType.Key;

	internal XmlQualifiedName Name => _name;

	internal string Match => _match;

	internal string Use => _use;

	internal XslKey(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		_name = XmlQualifiedName.Empty;
		_match = string.Empty;
		_use = string.Empty;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "key";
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
			case "match":
				_match = reader.Value;
				break;
			case "use":
				_use = reader.Value;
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
