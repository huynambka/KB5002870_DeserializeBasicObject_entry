namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslWithParam : XslVariableBase
{
	internal const string ElementName = "with-param";

	internal override XslInstructionType InstructionType => XslInstructionType.WithParam;

	internal XslWithParam(XmlParsable parentNode)
		: base("with-param", parentNode)
	{
	}
}
