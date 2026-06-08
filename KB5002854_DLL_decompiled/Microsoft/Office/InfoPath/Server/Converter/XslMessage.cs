using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslMessage : XslInstruction
{
	internal const string ElementName = "message";

	private bool _terminate;

	internal override XslInstructionType InstructionType => XslInstructionType.Message;

	internal bool Terminate => _terminate;

	internal XslMessage(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "message";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "terminate")
		{
			_terminate = XslParser.ParseYesNo(reader, this, defaultValue: false);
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
