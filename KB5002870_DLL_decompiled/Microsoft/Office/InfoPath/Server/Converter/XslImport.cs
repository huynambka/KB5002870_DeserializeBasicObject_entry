using System;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslImport : XslInstruction
{
	internal const string ElementName = "import";

	private Uri _href;

	internal override XslInstructionType InstructionType => XslInstructionType.Import;

	internal Uri Href => _href;

	internal XslImport(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "import";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "href")
		{
			if (!Uri.TryCreate(reader.Value, UriKind.RelativeOrAbsolute, out _href))
			{
				base.Log.Add(ConverterLogId.ConverterXslParseIllegalImportHref, base.LogLocation);
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}
}
