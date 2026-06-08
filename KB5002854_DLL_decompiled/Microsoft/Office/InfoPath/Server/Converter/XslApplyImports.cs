namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslApplyImports : XslInstruction
{
	internal const string ElementName = "apply-imports";

	internal override XslInstructionType InstructionType => XslInstructionType.ApplyImports;

	internal XslApplyImports(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "apply-imports";
		}
		return false;
	}
}
