using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslAttributeSet : XslInstruction
{
	internal const string ElementName = "attribute-set";

	private XmlQualifiedName _name;

	private List<XmlQualifiedName> _useAttributeSets;

	internal override XslInstructionType InstructionType => XslInstructionType.AttributeSet;

	internal XmlQualifiedName Name => _name;

	internal List<XmlQualifiedName> AttributeSets => _useAttributeSets;

	internal XslAttributeSet(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElements, parentNode)
	{
		_name = XmlQualifiedName.Empty;
		_useAttributeSets = new List<XmlQualifiedName>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "attribute-set";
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
			case "use-attribute-sets":
			{
				string[] array = reader.Value.Split(' ');
				foreach (string text in array)
				{
					if (text.Length > 0)
					{
						_useAttributeSets.Add(XslParser.ParseQualifiedName(reader, this, text));
					}
				}
				break;
			}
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

	internal override void ParseChild(XmlReader reader)
	{
		if (reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform" && reader.LocalName == "attribute")
		{
			XslAttribute xslAttribute = new XslAttribute(this);
			xslAttribute.Parse(reader);
			base.ChildInstructions.Add(xslAttribute);
		}
		else
		{
			base.ParseChild(reader);
		}
	}
}
