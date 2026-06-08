namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslVariable : XslVariableBase
{
	internal const string ElementName = "variable";

	internal override XslInstructionType InstructionType => XslInstructionType.Variable;

	internal XslVariable(XmlParsable parentNode)
		: base("variable", parentNode)
	{
	}
}
