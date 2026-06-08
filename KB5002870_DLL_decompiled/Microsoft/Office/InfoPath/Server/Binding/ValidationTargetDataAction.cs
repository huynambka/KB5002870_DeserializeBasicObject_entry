using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal sealed class ValidationTargetDataAction : TargetDataAction
{
	private string _tooltip;

	private string _message;

	internal ValidationTargetDataAction(string expressionId, string tooltip, string message)
		: base(expressionId)
	{
		_tooltip = tooltip;
		_message = message;
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteLiteralValue(ScriptWriter.Literal.False);
		scriptWriter.WriteVariableReference(_expressionId);
		scriptWriter.WriteValue(_tooltip);
		scriptWriter.WriteValue(_message);
		scriptWriter.WriteEndArray();
	}
}
