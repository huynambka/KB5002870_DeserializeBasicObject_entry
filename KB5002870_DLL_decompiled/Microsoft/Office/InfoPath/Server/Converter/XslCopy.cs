using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslCopy : XslInstruction
{
	internal const string ElementName = "copy";

	private List<XmlQualifiedName> _useAttributeSets;

	internal override XslInstructionType InstructionType => XslInstructionType.Copy;

	internal List<XmlQualifiedName> UseAttributeSets => _useAttributeSets;

	internal XslCopy(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_useAttributeSets = new List<XmlQualifiedName>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "copy";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "use-attribute-sets")
		{
			string[] array = reader.Value.Split(' ');
			foreach (string text in array)
			{
				if (text.Length > 0)
				{
					UseAttributeSets.Add(XslParser.ParseQualifiedName(reader, this, text));
				}
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}

	internal override void ParseChild(XmlReader reader)
	{
		XslInstruction xslInstruction = XslParser.ParseTemplate(reader, this);
		if (xslInstruction != null)
		{
			base.ChildInstructions.Add(xslInstruction);
		}
		else
		{
			base.ParseChild(reader);
		}
	}
}
