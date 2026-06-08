using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslStripSpace : XslInstruction
{
	internal const string ElementName = "strip-space";

	private List<string> _elements;

	internal override XslInstructionType InstructionType => XslInstructionType.StripSpace;

	internal List<string> Elements => _elements;

	internal XslStripSpace(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		_elements = new List<string>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "strip-space";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "elements")
		{
			string[] array = reader.Value.Split(' ', '\n', '\t');
			foreach (string item in array)
			{
				if (!_elements.Contains(item))
				{
					_elements.Add(item);
				}
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}
}
