using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal sealed class CalculationSourceDataAction : SourceDataAction
{
	private string _expressionId;

	internal CalculationSourceDataAction(ViewPath pathToTarget, string expressionId)
		: base(pathToTarget)
	{
		_expressionId = expressionId;
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteLiteralValue(ScriptWriter.Literal.True);
		_pathToTarget.WriteToScript(scriptWriter);
		scriptWriter.WriteVariableReference(_expressionId);
		scriptWriter.WriteEndArray();
	}
}
