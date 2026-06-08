using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal sealed class RefreshTargetDataAction : DataAction
{
	internal RefreshTargetDataAction()
	{
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteLiteralValue(ScriptWriter.Literal.False);
		scriptWriter.WriteEndArray();
	}
}
