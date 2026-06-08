using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslNamespaceAlias : XslInstruction
{
	internal const string ElementName = "namespace-alias";

	private string _stylesheetPrefix;

	private string _resultPrefix;

	internal override XslInstructionType InstructionType => XslInstructionType.NamespaceAlias;

	internal string StylesheetPrefix => _stylesheetPrefix;

	internal string ResultPrefix => _resultPrefix;

	internal XslNamespaceAlias(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		_stylesheetPrefix = string.Empty;
		_resultPrefix = string.Empty;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "namespace-alias";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "stylesheet-prefix":
				_stylesheetPrefix = reader.Value;
				break;
			case "result-prefix":
				_resultPrefix = reader.Value;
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
