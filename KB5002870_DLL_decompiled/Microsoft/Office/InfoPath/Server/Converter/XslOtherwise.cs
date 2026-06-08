using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslOtherwise : XslInstruction
{
	internal const string ElementName = "otherwise";

	internal override XslInstructionType InstructionType => XslInstructionType.Otherwise;

	internal XslOtherwise(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "otherwise";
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
