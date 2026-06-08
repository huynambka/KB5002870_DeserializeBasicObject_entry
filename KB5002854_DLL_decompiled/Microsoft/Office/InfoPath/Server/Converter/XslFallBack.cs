using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslFallBack : XslInstruction
{
	internal const string ElementName = "fallback";

	internal override XslInstructionType InstructionType => XslInstructionType.FallBack;

	internal XslFallBack(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "fallback";
		}
		return false;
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
