using System;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslInclude : XslInstruction
{
	internal const string ElementName = "include";

	private Uri _href;

	internal override XslInstructionType InstructionType => XslInstructionType.Include;

	internal Uri Href => _href;

	internal XslInclude(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "include";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "href")
		{
			if (!Uri.TryCreate(reader.Value, UriKind.RelativeOrAbsolute, out _href))
			{
				base.Log.Add(ConverterLogId.ConverterXslParseIllegalIncludeHref, base.LogLocation);
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}
}
