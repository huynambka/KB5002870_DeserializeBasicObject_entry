using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslCopyOf : XslInstruction
{
	internal const string ElementName = "copy-of";

	private string _selectXPath;

	internal override XslInstructionType InstructionType => XslInstructionType.CopyOf;

	internal string SelectXPath
	{
		get
		{
			return _selectXPath;
		}
		set
		{
			_selectXPath = value;
		}
	}

	internal XslCopyOf(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		_selectXPath = string.Empty;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "copy-of";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "select")
		{
			_selectXPath = reader.Value;
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}
}
