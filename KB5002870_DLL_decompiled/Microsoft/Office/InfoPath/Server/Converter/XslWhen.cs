using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslWhen : XslInstruction
{
	internal const string ElementName = "when";

	private string _test;

	internal override XslInstructionType InstructionType => XslInstructionType.When;

	internal string Test => _test;

	internal XslWhen(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_test = string.Empty;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "when";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "test")
		{
			_test = reader.Value;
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
