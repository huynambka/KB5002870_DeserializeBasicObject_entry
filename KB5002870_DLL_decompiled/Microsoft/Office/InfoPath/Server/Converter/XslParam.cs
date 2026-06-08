namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslParam : XslVariableBase
{
	internal const string ElementName = "param";

	internal override XslInstructionType InstructionType => XslInstructionType.Variable;

	internal XslParam(XmlParsable parentNode)
		: base("param", parentNode)
	{
	}
}
