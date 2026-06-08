using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslComment : XslInstruction
{
	internal const string ElementName = "comment";

	internal override XslInstructionType InstructionType => XslInstructionType.FallBack;

	internal XslComment(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "comment";
		}
		return false;
	}

	internal override void ParseChild(XmlReader reader)
	{
		XslInstruction xslInstruction = XslParser.ParseCharTemplate(reader, this);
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
