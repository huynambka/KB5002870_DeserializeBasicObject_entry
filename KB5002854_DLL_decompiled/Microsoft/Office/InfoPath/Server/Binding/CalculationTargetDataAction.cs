using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal sealed class CalculationTargetDataAction : TargetDataAction
{
	internal CalculationTargetDataAction(string expressionId)
		: base(expressionId)
	{
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteLiteralValue(ScriptWriter.Literal.False);
		scriptWriter.WriteVariableReference(_expressionId);
		scriptWriter.WriteEndArray();
	}
}
